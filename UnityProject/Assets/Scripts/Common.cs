using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Đọc phím: tự chạy được với cả Input System mới lẫn Input Manager cũ
public static class Inp
{
    public static float Horizontal()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current; if (k == null) return 0;
        float h = 0;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed) h -= 1;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) h += 1;
        return h;
#else
        float h = 0;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) h -= 1;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) h += 1;
        return h;
#endif
    }
    public static bool JumpDown()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current; if (k == null) return false;
        return k.spaceKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
#endif
    }
    public static bool PauseDown()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current; if (k == null) return false;
        return k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
#endif
    }
}

// Unity 6 đổi velocity -> linearVelocity; hàm này chạy được cả hai bản
public static class RbExt
{
    public static Vector2 GetVel(this Rigidbody2D rb)
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
    }
    public static void SetVel(this Rigidbody2D rb, Vector2 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }
}

public static class Gfx
{
    static readonly Dictionary<Color, Sprite> cache = new Dictionary<Color, Sprite>();

    // Sprite màu đặc 1x1 unit: dùng khi chưa gán asset (game vẫn chạy được)
    public static Sprite Solid(Color c)
    {
        if (cache.TryGetValue(c, out var s) && s != null) return s;
        var t = new Texture2D(4, 4);
        var px = new Color[16];
        for (int i = 0; i < 16; i++) px[i] = c;
        t.SetPixels(px); t.Apply(); t.filterMode = FilterMode.Point;
        s = Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        cache[c] = s;
        return s;
    }

    // Gắn ảnh nền phủ kín khung nhìn camera
    public static void Background(Camera cam, Sprite s)
    {
        if (s == null) return;
        var go = new GameObject("Background");
        go.transform.SetParent(cam.transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s; sr.sortingOrder = -100;
        float h = cam.orthographicSize * 2f, w = h * cam.aspect;
        float k = Mathf.Max(h / s.bounds.size.y, w / s.bounds.size.x);
        go.transform.localScale = new Vector3(k, k, 1);
        go.transform.localPosition = new Vector3(-s.bounds.center.x * k, -s.bounds.center.y * k, 10);
    }
}

// Giao diện IMGUI vẽ bằng code (không cần dựng Canvas) - khung chuẩn 1280x720
public static class UI
{
    public const float W = 1280f, H = 720f;
    static GUIStyle label, button;
    static Font font;
    public static void SetFont(Font f) { font = f; label = null; button = null; }
    public static void UseFont(Font f) { if (label != null) label.font = f; if (button != null) button.font = f; }

    public static void Begin()
    {
        GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / W, Screen.height / H, 1f));
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = true };
            button = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold };
            if (font != null) { label.font = font; button.font = font; }
        }
    }
    // Đặt cùng một màu cho mọi trạng thái (normal/hover/active/focused) => không còn hiệu ứng khi rê chuột
    static void SetColor(GUIStyle st, Color c)
    {
        st.normal.textColor = st.hover.textColor = st.active.textColor = st.focused.textColor = c;
        st.onNormal.textColor = st.onHover.textColor = st.onActive.textColor = st.onFocused.textColor = c;
    }
    public static void Dim(float a)
    {
        var old = GUI.color;
        GUI.color = new Color(0, 0, 0, a);
        GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
        GUI.color = old;
    }
    public static void Label(Rect r, string t, int size = 32, TextAnchor a = TextAnchor.UpperLeft)
    {
        label.fontSize = size; label.alignment = a;
        SetColor(label, Color.black);
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), t, label);
        SetColor(label, Color.white);
        GUI.Label(r, t, label);
    }
    public static void OutlinedLabel(Rect r, string t, int size = 36, TextAnchor a = TextAnchor.MiddleLeft)
    {
        label.fontSize = size; label.alignment = a;
        SetColor(label, Color.black);
        for (int dx = -2; dx <= 2; dx += 2)
            for (int dy = -2; dy <= 2; dy += 2)
                if (dx != 0 || dy != 0)
                    GUI.Label(new Rect(r.x + dx, r.y + dy, r.width, r.height), t, label);
        SetColor(label, Color.white);
        GUI.Label(r, t, label);
    }
    // Vẽ sprite (kể cả sprite cắt từ atlas), giữ đúng tỉ lệ trong khung r
    public static void DrawSprite(Rect r, Sprite s)
    {
        if (s == null || s.texture == null) return;
        var tr = s.textureRect; var tex = s.texture;
        var uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
        float k = Mathf.Min(r.width / tr.width, r.height / tr.height);
        float w = tr.width * k, h = tr.height * k;
        GUI.DrawTextureWithTexCoords(new Rect(r.x + (r.width - w) / 2f, r.y + (r.height - h) / 2f, w, h), tex, uv);
    }
    public static bool Button(Rect r, string t, int size = 30)
    {
        button.fontSize = size;
        return GUI.Button(r, t, button);
    }
}
