using System.Collections.Generic;
using UnityEngine;

// Đặt 1 object "AudioManager" trong MenuScene/GameScene. Tồn tại xuyên scene.
public class AudioManager : MonoBehaviour
{
    public static AudioManager I;
    [Range(0f, 1f)] public float masterVolume = 0.5f;
    public AudioClip bgm, coin, hit, jump, win, gameOver;

    [Header("SFX Offset (giây, -1 = tự cắt khoảng lặng đầu)")]
    public float coinOffset = -1f;
    public float hitOffset = -1f;
    public float jumpOffset = -1f;
    public float winOffset = -1f;
    public float gameOverOffset = -1f;

    AudioSource music;
    AudioSource[] sfxPool;
    int sfxIdx;
    readonly Dictionary<AudioClip, float> cachedOffsets = new Dictionary<AudioClip, float>();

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

        AudioListener.volume = masterVolume;

        music = gameObject.AddComponent<AudioSource>();
        music.clip = bgm;
        music.loop = true;
        music.volume = 0.5f;
        if (bgm != null) music.Play();

        sfxPool = new AudioSource[5];
        for (int i = 0; i < sfxPool.Length; i++)
        {
            sfxPool[i] = gameObject.AddComponent<AudioSource>();
            sfxPool[i].playOnAwake = false;
        }
    }

    float ResolveOffset(AudioClip c, float customOffset)
    {
        if (customOffset >= 0f) return customOffset;
        if (cachedOffsets.TryGetValue(c, out float cached)) return cached;

        float detected = 0f;
        if (c.loadType == AudioClipLoadType.DecompressOnLoad)
        {
            int maxSamples = Mathf.Min(c.samples, c.frequency * 2);
            if (maxSamples > 0)
            {
                float[] data = new float[maxSamples * c.channels];
                if (c.GetData(data, 0))
                {
                    int step = Mathf.Max(1, c.channels * 16);
                    for (int i = 0; i < data.Length; i += step)
                    {
                        if (Mathf.Abs(data[i]) > 0.02f)
                        {
                            detected = Mathf.Max(0f, (float)(i / c.channels) / c.frequency - 0.01f);
                            break;
                        }
                    }
                }
            }
        }
        cachedOffsets[c] = detected;
        return detected;
    }

    static void P(AudioClip c, float customOffset)
    {
        if (I == null || c == null || I.sfxPool == null) return;
        var src = I.sfxPool[I.sfxIdx++ % I.sfxPool.Length];
        float offset = I.ResolveOffset(c, customOffset);
        src.Stop();
        src.clip = c;
        src.time = Mathf.Clamp(offset, 0f, Mathf.Max(0f, c.length - 0.05f));
        src.Play();
    }

    public static void Coin()     { if (I != null) P(I.coin, I.coinOffset); }
    public static void Hit()      { if (I != null) P(I.hit, I.hitOffset); }
    public static void Jump()     { if (I != null) P(I.jump, I.jumpOffset); }
    public static void Win()      { if (I != null) P(I.win, I.winOffset); }
    public static void GameOver() { if (I != null) P(I.gameOver, I.gameOverOffset); }
}
