using UnityEngine;

// Dựng toàn bộ màn chơi bằng code. Sprite để trống => dùng khối màu (game vẫn chạy).
// Mặt đất top y = -4. 4 đoạn đất + 3 hố, 9 bệ, 10 xu, 7 quả thông, 2 quái, 1 đích.
public class LevelBuilder : MonoBehaviour
{
    [Header("Kéo sprite vào (có thể để trống)")]
    public Sprite background, ground, platform, coin, pine, enemy, goal;
    public Sprite[] idle, walk, jump;

    const float GroundTop = -4f;
    Transform root;

    GameObject New(string n) { var g = new GameObject(n); g.transform.SetParent(root, false); return g; }

    SpriteRenderer SR(GameObject g, Sprite s, Color fallback, int order)
    {
        var sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = s != null ? s : Gfx.Solid(fallback);
        sr.sortingOrder = order;
        return sr;
    }

    static void Fit(GameObject g, Sprite s, float height, float xMul = 1f)
    {
        float k = height / s.bounds.size.y;
        g.transform.localScale = new Vector3(k * xMul, k, 1f);
    }

    // đặt vật sao cho đáy sprite nằm trên mặt y = top
    static void PlaceOnTop(GameObject g, Sprite s, float x, float top)
    {
        g.transform.position = new Vector3(x, top - s.bounds.min.y * g.transform.localScale.y, 0f);
    }

    void Block(string n, float cx, float top, float w, float h, Sprite s, Color c)
    {
        var g = New(n);
        g.transform.position = new Vector3(cx, top - h / 2f, 0f);
        var sr = SR(g, s, c, 0);
        sr.drawMode = SpriteDrawMode.Tiled; sr.size = new Vector2(w, h);
        var bc = g.AddComponent<BoxCollider2D>(); bc.size = new Vector2(w, h);
    }

    void Wall(string n, float x)
    {
        var g = New(n); g.transform.position = new Vector3(x, 0, 0);
        g.AddComponent<BoxCollider2D>().size = new Vector2(1f, 40f);
    }

    void Pickup(string n, Sprite s, Color c, float x, float bottom, int pts)
    {
        var g = New(n);
        var sr = SR(g, s, c, 2);
        Fit(g, sr.sprite, 0.7f);
        PlaceOnTop(g, sr.sprite, x, bottom);
        var bc = g.AddComponent<BoxCollider2D>();
        bc.isTrigger = true; bc.size = sr.sprite.bounds.size * 1.2f; bc.offset = sr.sprite.bounds.center;
        g.AddComponent<Collectible>().points = pts;
    }

    void Enemy(string n, float x, float l, float r)
    {
        var g = New(n);
        var sr = SR(g, enemy, new Color(0.55f, 0.25f, 0.1f), 3);
        Fit(g, sr.sprite, 1f);
        PlaceOnTop(g, sr.sprite, x, GroundTop);
        var rb = g.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        var bc = g.AddComponent<BoxCollider2D>(); bc.size = sr.sprite.bounds.size * 0.9f; bc.offset = sr.sprite.bounds.center;
        var e = g.AddComponent<EnemyPatrol>(); e.left = l; e.right = r;
    }

    public PlayerController Build()
    {
        root = new GameObject("Level").transform;

        var cam = Camera.main;
        cam.orthographic = true; cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.45f, 0.75f, 1f);
        Gfx.Background(cam, background);

        // Mặt đất: 4 đoạn, giữa là 3 hố (14-17.5, 30-33.5, 46-49.5)
        float[,] seg = { { -8, 14 }, { 17.5f, 30 }, { 33.5f, 46 }, { 49.5f, 68 } };
        for (int i = 0; i < 4; i++)
            Block("Ground_" + i, (seg[i, 0] + seg[i, 1]) / 2f, GroundTop, seg[i, 1] - seg[i, 0], 2f, ground, new Color(0.45f, 0.3f, 0.15f));

        // Bệ: x, mặt trên y, rộng
        float[,] pl = {
            { 3, -2, 3 }, { 8, -2, 3 }, { 12.5f, -0.5f, 3 },
            { 22, -2, 3 }, { 27, -0.5f, 3 },
            { 38, -2, 3 }, { 43, -0.5f, 3 },
            { 54, -2, 3 }, { 59, -0.5f, 3 } };
        for (int i = 0; i < pl.GetLength(0); i++)
            Block("Platform_" + i, pl[i, 0], pl[i, 1], pl[i, 2], 0.6f, platform, new Color(0.8f, 0.5f, 0.2f));

        Wall("WallLeft", -8.5f); Wall("WallRight", 68.5f);

        // Xu (+10): x, y đáy
        float[,] coins = { { 3, -1.7f }, { 8, -1.7f }, { 12.5f, -0.2f }, { 22, -1.7f }, { 27, -0.2f },
                           { 38, -1.7f }, { 43, -0.2f }, { 54, -1.7f }, { 59, -0.2f }, { 15.75f, -1.5f } };
        for (int i = 0; i < coins.GetLength(0); i++)
            Pickup("Coin_" + i, coin, new Color(1f, 0.85f, 0.1f), coins[i, 0], coins[i, 1], 10);

        // Quả thông (+5)
        float[] pines = { -3, 10.5f, 24, 36, 41, 55, 61 };
        for (int i = 0; i < pines.Length; i++)
            Pickup("Pine_" + i, pine, new Color(0.15f, 0.5f, 0.2f), pines[i], GroundTop + 0.1f, 5);

        // Kẻ địch tuần tra
        Enemy("Enemy_0", 24, 19f, 29f);
        Enemy("Enemy_1", 40, 35f, 45f);

        // Đích
        var gg = New("Goal");
        var gsr = SR(gg, goal, new Color(1f, 0.9f, 0.2f), 1);
        Fit(gg, gsr.sprite, 3f, goal == null ? 0.35f : 1f);
        PlaceOnTop(gg, gsr.sprite, 65f, GroundTop);
        var gbc = gg.AddComponent<BoxCollider2D>(); gbc.isTrigger = true;
        gbc.size = gsr.sprite.bounds.size; gbc.offset = gsr.sprite.bounds.center;
        gg.AddComponent<GoalZone>();

        // Người chơi
        var p = New("Player");
        var psr = SR(p, (idle != null && idle.Length > 0) ? idle[0] : null, new Color(0.9f, 0.1f, 0.1f), 5);
        Fit(p, psr.sprite, 1.2f);
        PlaceOnTop(p, psr.sprite, 0f, GroundTop);
        var spawn = (Vector2)p.transform.position + Vector2.up * 0.05f;
        p.transform.position = spawn;
        var rb = p.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f; rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var bc = p.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(psr.sprite.bounds.size.x * 0.7f, psr.sprite.bounds.size.y * 0.95f);
        bc.offset = psr.sprite.bounds.center;
        bc.sharedMaterial = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
        var pc = p.AddComponent<PlayerController>();
        pc.Init(spawn, idle, walk, jump);

        var cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.target = p.transform;
        return pc;
    }
}
