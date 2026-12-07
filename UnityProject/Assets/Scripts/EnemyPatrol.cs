using System.Collections;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float left, right, speed = 2f;
    public bool dead;

    [Header("Animation")]
    public Sprite[] walkFrames;
    public Sprite[] deathFrames;
    public float fps = 8f;

    int dir = 1;
    bool attacking;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Collider2D col;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (dead || attacking) return;
        if (walkFrames != null && walkFrames.Length > 0 && sr != null)
            sr.sprite = walkFrames[(int)(Time.time * fps) % walkFrames.Length];
    }

    void FixedUpdate()
    {
        if (dead || attacking)
        {
            rb.SetVel(Vector2.zero);
            return;
        }
        float x = rb.position.x;
        if (x >= right) dir = -1; else if (x <= left) dir = 1;
        rb.SetVel(new Vector2(dir * speed, 0f));
        sr.flipX = dir > 0; // Sprite ốc sên gốc quay trái -> flipX khi đi phải
    }

    public void Attack()
    {
        if (dead || attacking) return;
        StartCoroutine(PlayAttack());
    }

    IEnumerator PlayAttack()
    {
        attacking = true;
        if (deathFrames != null && deathFrames.Length > 0 && sr != null)
            sr.sprite = deathFrames[0];
        yield return new WaitForSeconds(0.18f);
        if (!dead && walkFrames != null && walkFrames.Length > 0 && sr != null)
            sr.sprite = walkFrames[0];
        yield return new WaitForSeconds(0.12f);
        attacking = false;
    }

    public void Kill()
    {
        if (dead) return;
        dead = true;
        if (col != null) col.enabled = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;
        rb.SetVel(new Vector2(0f, 4.5f)); // Nảy nhẹ rồi rơi khỏi map kiểu Mario
        StartCoroutine(PlayDeath());
    }

    IEnumerator PlayDeath()
    {
        float elapsed = 0f;
        const float Duration = 0.85f;
        while (elapsed < Duration && transform.position.y > -10f)
        {
            if (deathFrames != null && deathFrames.Length > 0 && sr != null)
            {
                int idx = Mathf.Min(deathFrames.Length - 1, (int)(elapsed * 14f));
                sr.sprite = deathFrames[idx];
            }
            if (sr != null)
            {
                float alpha = Mathf.Clamp01(1f - (elapsed / Duration) * 0.85f);
                sr.color = new Color(1f, 1f, 1f, alpha);
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}
