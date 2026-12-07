using System.Collections;
using UnityEngine;

// Xu (points = 10) hoặc quả thông (points = 5): chỉ tính một lần, chạy vanish rồi hiện popup điểm
public class Collectible : MonoBehaviour
{
    public int points = 10;
    public Sprite[] frames;
    public Sprite[] vanishFrames;
    public float fps = 12f;
    public float vanishFps = 18f;

    bool taken;
    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    void Update()
    {
        if (!taken && frames != null && frames.Length > 0 && sr != null)
            sr.sprite = frames[(int)(Time.time * fps) % frames.Length];
    }

    void OnTriggerEnter2D(Collider2D o)
    {
        if (taken || o.GetComponent<PlayerController>() == null) return;
        taken = true;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        GameManager.I.AddScore(points);
        AudioManager.Coin();
        ScorePopup.Spawn(transform.position + Vector3.up * 0.65f, "+" + points, GameManager.I != null ? GameManager.I.font : null);
        StartCoroutine(PlayVanishThenDestroy());
    }

    IEnumerator PlayVanishThenDestroy()
    {
        if (vanishFrames != null && vanishFrames.Length > 0 && sr != null)
        {
            float step = 1f / Mathf.Max(1f, vanishFps);
            for (int i = 0; i < vanishFrames.Length; i++)
            {
                sr.sprite = vanishFrames[i];
                yield return new WaitForSeconds(step);
            }
        }

        if (sr != null) sr.enabled = false;
        Destroy(gameObject);
    }
}

public class ScorePopup : MonoBehaviour
{
    string text;
    Font font;
    float elapsed;
    const float Duration = 0.85f;
    const float RiseSpeed = 1.15f;

    public static void Spawn(Vector3 worldPos, string label, Font customFont)
    {
        var go = new GameObject("ScorePopup");
        go.transform.position = worldPos;
        var p = go.AddComponent<ScorePopup>();
        p.text = label;
        p.font = customFont;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        transform.position += Vector3.up * (RiseSpeed * Time.deltaTime);
        if (elapsed >= Duration) Destroy(gameObject);
    }

    void OnGUI()
    {
        var cam = Camera.main;
        if (cam == null || string.IsNullOrEmpty(text)) return;

        Vector3 sp = cam.WorldToScreenPoint(transform.position);
        if (sp.z < 0f) return;

        float guiX = sp.x;
        float guiY = Screen.height - sp.y;
        float alpha = Mathf.Clamp01(1f - (elapsed / Duration) * (elapsed / Duration));

        var style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(Screen.height * 0.042f),
            fontStyle = FontStyle.Bold
        };
        if (font != null) style.font = font;

        Rect r = new Rect(guiX - 90f, guiY - 30f, 180f, 60f);

        // Viền đen ngoài cùng (giống style +5,00 của Lep's World)
        style.normal.textColor = new Color(0f, 0f, 0f, alpha);
        for (int dx = -2; dx <= 2; dx += 2)
            for (int dy = -2; dy <= 2; dy += 2)
                if (dx != 0 || dy != 0)
                    GUI.Label(new Rect(r.x + dx, r.y + dy, r.width, r.height), text, style);

        // Viền xanh lá bên trong
        style.normal.textColor = new Color(0.12f, 0.82f, 0.22f, alpha);
        GUI.Label(new Rect(r.x - 1f, r.y, r.width, r.height), text, style);
        GUI.Label(new Rect(r.x + 1f, r.y, r.width, r.height), text, style);
        GUI.Label(new Rect(r.x, r.y - 1f, r.width, r.height), text, style);
        GUI.Label(new Rect(r.x, r.y + 1f, r.width, r.height), text, style);

        // Chữ trắng ở giữa
        style.normal.textColor = new Color(1f, 1f, 1f, alpha);
        GUI.Label(r, text, style);
    }
}
