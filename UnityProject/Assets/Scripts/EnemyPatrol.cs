using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float left, right, speed = 2f;
    public bool dead;
    int dir = 1;
    Rigidbody2D rb; SpriteRenderer sr;

    void Awake() { rb = GetComponent<Rigidbody2D>(); sr = GetComponent<SpriteRenderer>(); }

    void FixedUpdate()
    {
        float x = rb.position.x;
        if (x >= right) dir = -1; else if (x <= left) dir = 1;
        rb.SetVel(new Vector2(dir * speed, 0f));
        sr.flipX = dir > 0;
    }

    public void Kill() { if (dead) return; dead = true; Destroy(gameObject); }
}
