using UnityEngine;

// Đặt 1 object "AudioManager" trong MenuScene. Tồn tại xuyên scene,
// nếu quay lại menu sẽ có bản trùng -> tự huỷ => KHÔNG phát chồng nhạc.
public class AudioManager : MonoBehaviour
{
    public static AudioManager I;
    public AudioClip bgm, coin, hit, jump, win, gameOver;
    AudioSource music, sfx;

    void Awake()
    {
        if (I != null)
        {
            if (bgm != null && I.music != null && I.music.clip != bgm)
            {
                I.music.clip = bgm;
                I.music.Play();
            }
            Destroy(gameObject);
            return;
        }
        I = this;
        DontDestroyOnLoad(gameObject);
        music = gameObject.AddComponent<AudioSource>();
        music.clip = bgm; music.loop = true; music.volume = 0.5f;
        if (bgm != null) music.Play();
        sfx = gameObject.AddComponent<AudioSource>();
    }
    static void P(AudioClip c) { if (I != null && c != null) I.sfx.PlayOneShot(c); }
    public static void Coin() { if (I != null) P(I.coin); }
    public static void Hit() { if (I != null) P(I.hit); }
    public static void Jump() { if (I != null) P(I.jump); }
    public static void Win() { if (I != null) P(I.win); }
    public static void GameOver() { if (I != null) P(I.gameOver); }
}
