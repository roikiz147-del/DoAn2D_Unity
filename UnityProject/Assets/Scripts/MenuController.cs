using UnityEngine;
using UnityEngine.SceneManagement;

// Gắn vào 1 object rỗng trong MenuScene
public class MenuController : MonoBehaviour
{
    public Sprite background;
    public Font font;
    [Header("Bảng hướng dẫn (có thể để trống)")]
    public Sprite logo;        // chữ "Lep's World" cắt từ Menu-hd
    public Sprite coinIcon;    // xu vàng
    public Sprite pineIcon;    // quả thông xanh
    public string gameScene = "GameScene";
    bool help;

    void Start()
    {
        Time.timeScale = 1f;
        UI.SetFont(font);
        var cam = Camera.main;
        cam.orthographic = true; cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.45f, 0.75f, 1f);
        Gfx.Background(cam, background);
    }

    void OnGUI()
    {
        UI.Begin();
        if (!help)
        {
            UI.Label(new Rect(0, 90, UI.W, 100), "MARIO ĂN NẤM", 80, TextAnchor.MiddleCenter);
            if (UI.Button(new Rect(490, 270, 300, 70), "Bắt đầu chơi")) SceneManager.LoadScene(gameScene);
            if (UI.Button(new Rect(490, 360, 300, 70), "Hướng dẫn")) help = true;
            if (UI.Button(new Rect(490, 450, 300, 70), "Thoát")) Application.Quit();
        }
        else DrawHelp();
    }

    void Row(float y, float h, Sprite icon, string text)
    {
        if (icon != null) UI.DrawSprite(new Rect(290, y, 50, 50), icon);
        else UI.Label(new Rect(290, y, 50, 50), "-", 32, TextAnchor.UpperCenter);
        UI.Label(new Rect(355, y, 640, h), text, 28);
    }

    void DrawHelp()
    {
        UI.Dim(0.65f);
        if (logo != null) UI.DrawSprite(new Rect(340, 20, 600, 130), logo);
        else UI.Label(new Rect(0, 40, UI.W, 90), "LEP'S WORLD", 64, TextAnchor.MiddleCenter);

        UI.Label(new Rect(290, 150, 700, 40), "HƯỚNG DẪN", 30);
        Row(195, 45, null, "A / D (hoặc mũi tên Trái/Phải): di chuyển");
        Row(245, 45, null, "Space (hoặc W / mũi tên Lên): nhảy");
        Row(295, 45, null, "P hoặc Esc: tạm dừng / tiếp tục");
        Row(345, 45, coinIcon, "Xu vàng: +10 điểm");
        Row(395, 45, pineIcon, "Quả thông xanh: +5 điểm");
        Row(445, 80, null, "Mục tiêu: vượt hố và bệ, giẫm lên đầu quái để diệt, chạm cờ ở đích");
        Row(525, 80, null, "Thắng: về đích khi còn mạng. Thua: hết 3 mạng (chạm quái bên hông hoặc rơi hố mất 1 mạng)");

        if (UI.Button(new Rect(490, 630, 300, 65), "Trở về menu")) help = false;
    }
}