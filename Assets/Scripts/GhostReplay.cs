using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GhostReplay : MonoBehaviour
{
    public enum RoomChoice
    {
        None,
        Explicit,
        Implicit,
        SkillTest
    }

    [Header("Ghost")] [SerializeField] Transform ghostRoot;
    [SerializeField] GameObject ghostPrefab;
    [SerializeField, Range(0f, 1f)] float baseAlpha = 0.28f;

    [SerializeField] Color[] palette = new Color[]
    {
        new Color(1f, 0.35f, 0.35f, 1f),
        new Color(0.35f, 1f, 0.35f, 1f),
        new Color(0.35f, 0.6f, 1f, 1f),
        new Color(1f, 0.85f, 0.35f, 1f),
        new Color(1f, 0.35f, 1f, 1f),
        new Color(0.35f, 1f, 1f, 1f),
    };

    [Header("Playback")] [SerializeField] GameObject defaultCamera;
    [SerializeField] bool playOnStart = true;
    [SerializeField] float timeScale = 1f;

    [Header("Rooms")] [SerializeField] RoomChoice selectedRoom = RoomChoice.None;

    [System.Serializable]
    public class RoomBinding
    {
        public RoomChoice room;
        public string roomId;
        public GameObject cameraToEnable;
    }

    [SerializeField] RoomBinding[] bindings;

    int _generation = 0;
    string roomId;
    int colorIndex = 0;
    readonly List<GameObject> activeGhosts = new();
    RoomChoice _lastRoom = RoomChoice.None;
    Coroutine _bulkLoadRoutine;

    void Start()
    {
        ApplyRoomSelection(selectedRoom, playOnStart);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!isActiveAndEnabled) return;

        if (_lastRoom != selectedRoom)
        {
            _lastRoom = selectedRoom;
            if (Application.isPlaying)
                ApplyRoomSelection(selectedRoom, true);
            else
                EnableOnlyCameraFor(selectedRoom);
        }
    }
#endif

    public void ApplyRoomSelection(RoomChoice choice, bool reload)
    {
        var bind = GetBinding(choice);
        roomId = bind?.roomId ?? null;
        EnableOnlyCameraFor(choice);

        ++_generation;
        
        if (!reload) return;

        if (_bulkLoadRoutine != null) StopCoroutine(_bulkLoadRoutine);
        StopAllCoroutines();
        KillAllGhosts();
        colorIndex = 0;

        if (!string.IsNullOrEmpty(roomId))
            _bulkLoadRoutine = StartCoroutine(LoadAndPlayAllInRoom_Co(roomId, _generation));
    }

    RoomBinding GetBinding(RoomChoice choice)
    {
        if (bindings == null) return null;
        foreach (var b in bindings)
            if (b != null && b.room == choice)
                return b;
        return null;
    }

    void EnableOnlyCameraFor(RoomChoice choice)
    {
        if (bindings == null) return;

        foreach (var b in bindings)
        {
            if (b?.cameraToEnable == null) continue;
            b.cameraToEnable.SetActive(false);
        }

        if (choice == RoomChoice.None)
        {
            if (defaultCamera != null)
                defaultCamera.SetActive(true);
        }
        else
        {
            if (defaultCamera != null)
                defaultCamera.SetActive(false);

            var bind = GetBinding(choice);
            if (bind?.cameraToEnable != null)
                bind.cameraToEnable.SetActive(true);
        }
    }


    void KillAllGhosts()
    {
        foreach (var g in activeGhosts)
            if (g) Destroy(g);
        activeGhosts.Clear();

        if (ghostRoot)
        {
            for (int i = ghostRoot.childCount - 1; i >= 0; i--)
                Destroy(ghostRoot.GetChild(i).gameObject);
        }
    }
    
    IEnumerator LoadAndPlayAllInRoom_Co(string rid, int gen)
    {
        var dir = Path.Combine(Application.persistentDataPath, "attempts", rid);
        if (!Directory.Exists(dir)) yield break;

        var files = Directory.GetFiles(dir, "*.json");

        foreach (var f in files)
            StartCoroutine(PlayOne(f, gen));
    }
    
    IEnumerator PlayOne(string path, int gen)
    {
        if (gen != _generation) yield break;

        var json = File.ReadAllText(path);
        var log = JsonUtility.FromJson<AttemptLog>(json);

        if (gen != _generation) yield break;

        var ghost = Instantiate(ghostPrefab, ghostRoot ? ghostRoot : null);
        activeGhosts.Add(ghost);

        var sr = ghost.GetComponentInChildren<SpriteRenderer>();
        if (sr)
        {
            sr.color = (log.reasonEnd == "death")
                ? new Color(1, 0.3f, 0.3f, baseAlpha)
                : NextColor();
        }

        int i = 0;
        while (i < log.frames.Count)
        {
            if (gen != _generation)
            {
                if (ghost) Destroy(ghost);
                yield break;
            }

            var frame = log.frames[i];
            ghost.transform.position = frame.pos;

            var ls = ghost.transform.localScale;
            ghost.transform.localScale =
                new Vector3(frame.facingRight ? Mathf.Abs(ls.x) : -Mathf.Abs(ls.x), ls.y, ls.z);

            float nextT = (i + 1 < log.frames.Count) ? log.frames[i + 1].t : frame.t + 1f / log.sampleRate;
            float dt = (nextT - frame.t) / Mathf.Max(0.0001f, timeScale);
            i++;

            if (dt > 0f) yield return new WaitForSeconds(dt);
            else yield return null;
        }

        Destroy(ghost, 2f);
    }
    
    Color NextColor()
    {
        if (palette == null || palette.Length == 0) return new Color(1, 1, 1, baseAlpha);
        var c = palette[colorIndex % palette.Length];
        colorIndex++;
        c.a = baseAlpha;
        return c;
    }
}