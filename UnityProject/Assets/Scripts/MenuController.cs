using UnityEngine;
using UnityEngine.SceneManagement;

// Gắn vào 1 object rỗng trong MenuScene
public class MenuController : MonoBehaviour
{
    public Sprite background;
    public Font font;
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
        else
        {
            UI.Dim(0.65f);
            UI.Label(new Rect(0, 30, UI.W, 70), "HƯỚNG DẪN", 56, TextAnchor.MiddleCenter);
            UI.Label(new Rect(200, 110, 880, 480),
                "ĐIỀU KHIỂN\n" +
                "- Phím mũi tên Trái/Phải (hoặc A/D): đi trái/phải\n" +
                "- Space / mũi tên Lên / W: nhảy (chỉ nhảy khi đang chạm đất hoặc đứng trên bệ)\n" +
                "- P hoặc Esc: tạm dừng / tiếp tục\n\n" +
                "MỤC TIÊU\n" +
                "- Vượt các bệ và hố, thu xu (+10 điểm) và quả thông (+5 điểm), chạm cột cờ ở đích.\n\n" +
                "THẮNG / THUA\n" +
                "- Thắng: về đích khi còn mạng.\n" +
                "- Thua: hết 3 mạng. Chạm quái bên hông hoặc rơi xuống hố mất 1 mạng.\n" +
                "- Giẫm lên đầu quái khi đang rơi để tiêu diệt nó.", 26);
            if (UI.Button(new Rect(490, 610, 300, 70), "Trở về menu")) help = false;
        }
    }
}
