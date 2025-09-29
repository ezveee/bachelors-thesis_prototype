using UnityEngine;
using System.Collections;

[ExecuteAlways]
public class PlayerAttack : MonoBehaviour
{
    [Header("Refs")] public Rigidbody2D rb;
    public CapsuleCollider2D capsule;
    public Transform frontHitbox;
    public Transform downHitbox;
    public Transform facingRoot;
    public SpriteRenderer sprite;
    public PlayerMovement movement;

    [Header("Hitbox Sizes (world units)")] public Vector2 frontSize = new(0.9f, 0.6f);
    public Vector2 downSize = new(0.6f, 0.6f);
    public float margin = 0.15f;

    [Header("Layers")] public LayerMask hitMask;
    public LayerMask pogoMask;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.18f;

    [Header("Timing")] public float activeTime = 0.08f;
    public float cooldown = 0.12f;

    [Header("Pogo")] public float pogoHorizontalDamp = 0.2f;
    public bool IsDownSlashActive { get; private set; }

    [Header("Slash Visual")] public Sprite slashSprite;
    public Color slashColor = Color.white;
    public float slashLength = 1.0f;
    public float slashThickness = 1.0f;
    public float slashLife = 0.12f;
    public string slashSortingLayer = "Foreground";
    public AudioSource audioSource;
    public AudioClip slashSfx;

    [SerializeField] int vfxPoolSize = 5;
    SpriteRenderer[] vfxPool;
    int vfxIdx;

    bool canAttack = true;

    void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
        capsule = GetComponent<CapsuleCollider2D>();
        if (!facingRoot) facingRoot = transform;
        if (!movement) movement = GetComponent<PlayerMovement>();
    }

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!capsule) capsule = GetComponent<CapsuleCollider2D>();
        if (!movement) movement = GetComponent<PlayerMovement>();

        if (Application.isPlaying) BuildVfxPool();
    }

    void OnValidate()
    {
        AlignHitboxes();
    }

    void Update()
    {
        if (!Application.isPlaying || !canAttack) return;

        if (Input.GetButtonDown("Fire1"))
        {
            bool grounded = groundCheck
                ? Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)
                : false;

            bool wantDownSlash = Input.GetAxisRaw("Vertical") < -0.3f && !grounded;
            StartCoroutine(DoAttack(wantDownSlash));
        }
    }

    void LateUpdate()
    {
        AlignHitboxes();
    }

    void BuildVfxPool()
    {
        if (!slashSprite || vfxPool != null) return;

        vfxPool = new SpriteRenderer[vfxPoolSize];
        for (int i = 0; i < vfxPoolSize; i++)
        {
            var go = new GameObject($"SlashVFX_{i}");
            go.transform.SetParent(null, true);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = slashSprite;
            sr.color = new Color(slashColor.r, slashColor.g, slashColor.b, 0f);
            if (!string.IsNullOrEmpty(slashSortingLayer)) sr.sortingLayerName = slashSortingLayer;
            sr.sortingOrder = 10;
            go.SetActive(false);
            vfxPool[i] = sr;
        }
    }

    IEnumerator DoAttack(bool down)
    {
        canAttack = false;
        IsDownSlashActive = down;

        SpawnSlashVfx(down);

        Transform hb = down ? downHitbox : frontHitbox;
        Vector2 size = down ? downSize : frontSize;

        bool pogoTriggered = false;

        float t = 0f;
        while (t < activeTime)
        {
            var hits = Physics2D.OverlapBoxAll(hb.position, size, 0f, hitMask);
            foreach (var h in hits)
            {
                if (h.TryGetComponent(out IDamageable dmg))
                    dmg.TakeDamage(1, hb.position, (h.transform.position - transform.position).normalized);
                
                if (!h.TryGetComponent(out Lever lever))
                    lever = h.GetComponentInParent<Lever>();
                if (lever) lever.Activate();
            }

            if (!pogoTriggered && down && Physics2D.OverlapBox(hb.position, size, 0f, pogoMask))
            {
                if (pogoHorizontalDamp > 0f && rb is not null)
                {
                    rb.linearVelocity = new Vector2(
                        rb.linearVelocity.x * (1f - pogoHorizontalDamp),
                        rb.linearVelocity.y
                    );
                }

                movement?.OnPogoBounce();
                pogoTriggered = true;
            }

            t += Time.deltaTime;
            yield return null;
        }

        IsDownSlashActive = false;
        yield return new WaitForSeconds(cooldown);
        canAttack = true;
    }

    void AlignHitboxes()
    {
        if (!capsule) return;

        var b = capsule.bounds;
        Vector2 center = b.center;
        Vector2 ext = b.extents;

        float dir = GetDir();

        if (frontHitbox)
        {
            float x = center.x + dir * (ext.x + margin + frontSize.x * 0.5f);
            float y = center.y;
            frontHitbox.position = new Vector3(x, y, frontHitbox.position.z);
        }

        if (downHitbox)
        {
            float x = center.x;
            float y = center.y - (ext.y + margin + downSize.y * 0.5f);
            downHitbox.position = new Vector3(x, y, downHitbox.position.z);
        }
    }

    void SpawnSlashVfx(bool down)
    {
        if (vfxPool == null) return;

        var sr = vfxPool[vfxIdx];
        vfxIdx = (vfxIdx + 1) % vfxPool.Length;

        Transform hb = down ? downHitbox : frontHitbox;

        Vector2 size = down ? downSize : frontSize;
        float baseLen = down ? size.y : size.x;
        float baseThk = down ? size.x : size.y;
        float len = baseLen * slashLength;
        float thk = baseThk * slashThickness;

        float dir = GetDir();
        float angle = down ? -90f : (dir > 0 ? 0f : 180f);

        var t = sr.transform;
        t.position = hb.position;
        t.rotation = Quaternion.Euler(0f, 0f, angle);
        t.localScale = new Vector3(len, thk, 1f);

        var c = slashColor;
        c.a = 1f;
        sr.color = c;
        sr.gameObject.SetActive(true);

        StartCoroutine(FadeAndHide(sr, slashLife));
    }

    IEnumerator FadeAndHide(SpriteRenderer sr, float life)
    {
        float t = 0f;
        var c = sr.color;
        while (t < life)
        {
            c.a = 1f - (t / life);
            sr.color = c;
            t += Time.deltaTime;
            yield return null;
        }

        sr.gameObject.SetActive(false);
    }

    float GetDir()
    {
        if (sprite) return sprite.flipX ? -1f : 1f;
        var root = facingRoot ? facingRoot : transform;
        return (root.localScale.x >= 0f) ? 1f : -1f;
    }

    void OnDrawGizmosSelected()
    {
        if (frontHitbox != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(frontHitbox.position, frontSize);
        }

        if (downHitbox != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(downHitbox.position, downSize);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}

public interface IDamageable
{
    void TakeDamage(int amount, Vector2 hitPoint, Vector2 direction);
}