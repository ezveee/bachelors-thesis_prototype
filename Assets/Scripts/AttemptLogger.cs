using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class AttemptFrame {
    public float t;
    public Vector2 pos;
    public bool facingRight;
    public bool grounded;
}

[Serializable]
public class AttemptLog {
    public string attemptId;
    public string roomId;
    public string playerVersion;
    public string reasonEnd;
    public float sampleRate;
    public List<AttemptFrame> frames = new();
}

public class AttemptLogger : MonoBehaviour {
    [Header("Recording")]
    [SerializeField] float sampleRate = 20f;
    [SerializeField] string roomId = "";
    [SerializeField] Transform player;
    [SerializeField] Func<bool> isGrounded;
    [SerializeField] Func<bool> isFacingRight;

    float _nextSampleAt;
    float _t;
    bool _recording;

    AttemptLog _log;

    void Awake() {
        if (player == null) player = transform;
        if (string.IsNullOrEmpty(roomId))
            roomId = gameObject.scene.name;
    }
    
    public void SetRoom(string id)
    {
        roomId = id;
    }

    public void BeginAttempt(string reasonStart = "spawn") {
        _log = new AttemptLog {
            attemptId = $"{DateTime.UtcNow:yyyyMMdd_HHmmssfff}",
            roomId = roomId,
            playerVersion = Application.version,
            reasonEnd = "",
            sampleRate = sampleRate
        };
        _t = 0f;
        _nextSampleAt = 0f;
        _recording = true;
        SampleFrame(force:true);
    }

    public string EndAttempt(string reasonEnd) {
        if (!_recording) return null;
        _recording = false;
        _log.reasonEnd = reasonEnd;
        var json = JsonUtility.ToJson(_log);
        var dir = Path.Combine(Application.persistentDataPath, "attempts", roomId);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{_log.attemptId}.json");
        File.WriteAllText(path, json);
        return path;
    }

    void FixedUpdate() {
        if (!_recording) return;
        _t += Time.fixedDeltaTime;
        if (_t >= _nextSampleAt) {
            SampleFrame();
            _nextSampleAt += 1f / sampleRate;
        }
    }

    void SampleFrame(bool force=false) {
        var f = new AttemptFrame {
            t = _t,
            pos = player.position,
            grounded = isGrounded?.Invoke() ?? false,
            facingRight = isFacingRight?.Invoke() ?? (player.localScale.x >= 0f)
        };
        _log.frames.Add(f);
    }

    public void OnDeath() {
        EndAttempt("death");
    }
    public void OnGoalReached() {
        EndAttempt("goal");
    }
}
