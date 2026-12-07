using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float speed = 6f, jumpVelocity = 12.5f;
    public string StateName = "Idle";
    public bool Invulnerable => invul > 0f;

    [Header("Sprites")]
    public Sprite[] idle;
    public Sprite[] walk;
    public Sprite[] jump;

    Rigidbody2D rb; SpriteRenderer sr, hatSr; Collider2D col;
    Vector2 spawn;
    float h, invul;
    bool grounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        var hat = transform.Find("Hat");
        if (hat != null) hatSr = hat.GetComponent<SpriteRenderer>();
        spawn = transform.position;
    }

    public void Init(Vector2 spawnPoint, Sprite[] idleS, Sprite[] walkS, Sprite[] jumpS)
    {
        spawn = spawnPoint; idle = idleS; walk = walkS; jump = jumpS;
        rb = GetComponent<Rigidbody2D>(); sr = GetComponent<SpriteRenderer>(); col = GetComponent<Collider2D>();
    }

    public void Respawn()
    {
        transform.position = spawn;
        rb.SetVel(Vector2.zero);
        invul = 1.5f;   // tránh bị trừ nhiều mạng cho cùng một lần va chạm
    }

    bool CheckGround()
    {
        if (rb.GetVel().y > 0.1f) return false;
        var b = col.bounds;
        var hits = Physics2D.OverlapBoxAll(new Vector2(b.center.x, b.min.y - 0.05f), new Vector2(b.size.x * 0.9f, 0.1f), 0f);
        foreach (var c in hits) if (c != col && !c.isTrigger) return true;
        return false;
    }

    void Update()
    {
        if (GameManager.I == null || GameManager.I.State != GameState.Playing) return;
        h = Inp.Horizontal();
        grounded = CheckGround();
        if (Inp.JumpDown() && grounded)       // chỉ nhảy khi chạm đất/bệ => không nhảy lặp trên không
        {
            var v = rb.GetVel(); v.y = jumpVelocity; rb.SetVel(v);
            grounded = false;
            AudioManager.Jump();
        }
        Animate();
        if (invul > 0f) { invul -= Time.deltaTime; sr.enabled = ((int)(Time.time * 12f) % 2) == 0 || invul <= 0f; }
        else sr.enabled = true;
        if (hatSr != null) hatSr.enabled = sr.enabled;
        if (transform.position.y < -8f) GameManager.I.LoseLife(true);   // rơi hố
    }

    void FixedUpdate()
    {
        if (GameManager.I == null || GameManager.I.State != GameState.Playing) return;
        var v = rb.GetVel(); v.x = h * speed; rb.SetVel(v);
    }

    void Animate()
    {
        Sprite[] set;
        if (!grounded) { StateName = "Jump"; set = jump; }
        else if (Mathf.Abs(h) > 0.01f) { StateName = "Walk"; set = walk; }
        else { StateName = "Idle"; set = idle; }
        if (set == null || set.Length == 0) set = idle;
        if (set != null && set.Length > 0) sr.sprite = set[(int)(Time.time * 10f) % set.Length];
        if (h > 0.01f) sr.flipX = false; else if (h < -0.01f) sr.flipX = true;   // quay mặt theo hướng đi
        if (hatSr != null) hatSr.flipX = sr.flipX;
    }

    void OnCollisionEnter2D(Collision2D c) { HitEnemy(c); }
    void OnCollisionStay2D(Collision2D c) { HitEnemy(c); }

    void HitEnemy(Collision2D c)
    {
        var e = c.collider.GetComponent<EnemyPatrol>();
        if (e == null || e.dead || GameManager.I == null || GameManager.I.State != GameState.Playing) return;
        bool stomp = rb.GetVel().y <= 0.5f && col.bounds.min.y > c.collider.bounds.center.y;   // đang rơi + chân ở trên quái
        if (stomp)
        {
            e.Kill();
            var v = rb.GetVel(); v.y = 8f; rb.SetVel(v);   // nảy lên
            AudioManager.Hit();
        }
        else
        {
            e.Attack();
            GameManager.I.LoseLife();                       // chạm hông
        }
    }
}
