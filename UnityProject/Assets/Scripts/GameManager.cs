using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Paused, Won, GameOver }

// Gắn vào object "Game" trong GameScene (cùng với LevelBuilder)
[RequireComponent(typeof(LevelBuilder))]
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public int startLives = 3;
    public Font font;
    public Font uiFont;
    public string menuScene = "MenuScene";

    [Header("HUD Icons")]
    public Sprite livesIcon;
    public Sprite scoreIcon;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public GameState State { get; private set; }
    PlayerController player;

    void Awake()
    {
        I = this;
        UI.SetFont(font);
        Time.timeScale = 1f;
        Score = 0; Lives = startLives; State = GameState.Playing;
        player = FindObjectOfType<PlayerController>();
        if (player == null) player = GetComponent<LevelBuilder>().Build();
    }
    void OnDestroy() { Time.timeScale = 1f; }

    void Update()
    {
        if (Inp.PauseDown())
        {
            if (State == GameState.Playing) Pause();
            else if (State == GameState.Paused) Resume();
        }
    }

    public void Pause() { if (State != GameState.Playing) return; State = GameState.Paused; Time.timeScale = 0f; }
    public void Resume() { if (State != GameState.Paused) return; State = GameState.Playing; Time.timeScale = 1f; }

    public void AddScore(int p) { if (State == GameState.Playing) Score += p; }

    // fell = rơi hố (luôn tính); va chạm quái bị chặn khi đang bất tử ngắn sau hồi sinh
    public void LoseLife(bool fell = false)
    {
        if (State != GameState.Playing) return;
        if (!fell && player.Invulnerable) return;
        Lives--;
        AudioManager.Hit();
        if (Lives <= 0)
        {
            Lives = 0; State = GameState.GameOver; Time.timeScale = 0f;
            AudioManager.GameOver();
        }
        else player.Respawn();   // giữ nguyên điểm và xu đã thu
    }

    public void Win()
    {
        if (State != GameState.Playing || Lives <= 0) return;
        State = GameState.Won; Time.timeScale = 0f;
        AudioManager.Win();
    }

    public void Restart() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void ToMenu() { Time.timeScale = 1f; SceneManager.LoadScene(menuScene); }

    void OnGUI()
    {
        UI.Begin();
        UI.UseFont(font);
        if (livesIcon != null)
        {
            UI.DrawSprite(new Rect(20, 12, 52, 52), livesIcon);
            UI.OutlinedLabel(new Rect(80, 14, 240, 48), "x " + Lives.ToString("00"), 36, TextAnchor.MiddleLeft);
        }
        else
        {
            UI.OutlinedLabel(new Rect(20, 14, 240, 48), "Lives: " + Lives, 36, TextAnchor.MiddleLeft);
        }

        if (scoreIcon != null)
        {
            UI.DrawSprite(new Rect(24, 72, 44, 44), scoreIcon);
            UI.OutlinedLabel(new Rect(80, 70, 280, 48), ": " + Score, 34, TextAnchor.MiddleLeft);
        }
        else
        {
            UI.OutlinedLabel(new Rect(20, 70, 280, 48), "Score: " + Score, 34, TextAnchor.MiddleLeft);
        }

        // Dùng font hỗ trợ tiếng Việt (Inter) cho menu Tạm dừng, Chiến thắng, Trạng thái
        UI.UseFont(uiFont != null ? uiFont : font);
        if (player != null) UI.Label(new Rect(20, 675, 500, 40), "Trạng thái: " + player.StateName, 22);

        if (State == GameState.Playing)
        {
            if (UI.Button(new Rect(1110, 15, 150, 50), "Tạm dừng", 24)) Pause();
        }
        else if (State == GameState.Paused)
        {
            UI.Dim(0.6f);
            UI.Label(new Rect(0, 150, UI.W, 100), "TẠM DỪNG", 70, TextAnchor.MiddleCenter);
            if (UI.Button(new Rect(490, 280, 300, 65), "Tiếp tục")) Resume();
            if (UI.Button(new Rect(490, 360, 300, 65), "Chơi lại")) Restart();
            if (UI.Button(new Rect(490, 440, 300, 65), "Về menu")) ToMenu();
        }
        else
        {
            UI.Dim(0.6f);
            UI.Label(new Rect(0, 150, UI.W, 100), State == GameState.Won ? "CHIẾN THẮNG!" : "GAME OVER", 70, TextAnchor.MiddleCenter);
            UI.Label(new Rect(0, 245, UI.W, 60), "Điểm: " + Score, 40, TextAnchor.MiddleCenter);
            if (UI.Button(new Rect(490, 340, 300, 65), "Chơi lại")) Restart();
            if (UI.Button(new Rect(490, 420, 300, 65), "Về menu")) ToMenu();
        }
    }
}
