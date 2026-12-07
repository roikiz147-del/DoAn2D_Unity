using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class SpriteSetup
{
    public const string LepPath = "Assets/Leps_World/Images/Lep.png";
    public const string CoinsPath = "Assets/Leps_World/Images/Coins-hd.png";
    public const string PinePath = "Assets/Leps_World/Images/Tannenzapfen-hd.png";
    public const string EnemiesPath = "Assets/Leps_World/Images/LW3_Enemies.png";
    public const string LW3AssetsPath = "Assets/Leps_World/Images/LW3_Assets.png";
    public const string World1BgPath = "Assets/Leps_World/Images/LW3_World01-hd.png";
    public const string LevelSelectPath = "Assets/Leps_World/Images/LevelSelect.png";
    public const string FontPath = "Assets/Leps_World/Fonts/Doctor Soos Bold.ttf";
    public const string InterFontPath = "Assets/Leps_World/Fonts/Inter-VariableFont_opsz,wght.ttf";
    public const string World1MusicPath = "Assets/Leps_World/Sound/World_1.mp3";
    public const string MenuMusicPath = "Assets/Leps_World/Sound/MainMenu.mp3";
    public const string CoinSfxPath = "Assets/Leps_World/Sound/coin-recieved.mp3";
    public const string HitSfxPath = "Assets/Leps_World/Sound/hit.mp3";
    public const string JumpSfxPath = "Assets/Leps_World/Sound/jump.mp3";
    public const string WinSfxPath = "Assets/Leps_World/Sound/game-winner.mp3";
    public const string GameOverSfxPath = "Assets/Leps_World/Sound/game-over.mp3";
    public const string TileMap1Path = "Assets/Leps_World/Images/TileMap_1.png";
    public const string WhiteSquarePath = "Assets/Sprites/WhiteSquare.png";
    public const string NoFrictionPath = "Assets/Sprites/NoFriction.physicsMaterial2D";

    static readonly Rect[] LepRects = new Rect[]
    {
        new Rect(  3, 236, 37, 18), // 0: hat
        new Rect(  3, 178, 31, 56), // 1
        new Rect( 36, 178, 30, 56), // 2
        new Rect( 69, 232, 37, 19), // 3: hat
        new Rect( 69, 176, 39, 53), // 4
        new Rect(108, 233, 38, 18), // 5: hat
        new Rect(111, 173, 37, 52), // 6
        new Rect(150, 170, 35, 54), // 7
        new Rect(189, 170, 31, 53), // 8
        new Rect(223, 170, 31, 53), // 9
        new Rect(257, 170, 31, 53), // 10
        new Rect(291, 170, 31, 54), // 11
        new Rect(325, 222, 31, 32), // 12: horseshoe
        new Rect(325, 168, 31, 52), // 13
        new Rect(358, 168, 36, 49), // 14: walk/run stride
        new Rect(359, 221, 31, 31), // 15: horseshoe
        new Rect(393, 221, 31, 31), // 16: horseshoe
        new Rect(396, 164, 30, 41), // 17
        new Rect(  2, 120, 32, 55), // 18
        new Rect( 36, 120, 30, 56), // 19
        new Rect( 68, 118, 30, 56), // 20
        new Rect(101, 116, 38, 54), // 21
        new Rect(142, 114, 38, 53), // 22
        new Rect(182, 114, 35, 54), // 23
        new Rect(221, 114, 31, 53), // 24: walk passing
        new Rect(255, 115, 31, 53), // 25
        new Rect(289, 114, 31, 53), // 26: idle stand
        new Rect(322, 114, 38, 51), // 27
        new Rect(363, 112, 35, 50), // 28: walk/run stride
        new Rect(  3,  62, 49, 56), // 29
        new Rect( 54,  60, 30, 55), // 30
        new Rect( 87,  60, 39, 53), // 31
        new Rect(129,  58, 39, 54), // 32
        new Rect(170,  58, 38, 54), // 33
        new Rect(211,  58, 33, 54), // 34: walk step
        new Rect(247,  58, 31, 54), // 35: walk passing
        new Rect(281,  58, 31, 54), // 36: jump knee up
        new Rect(315,  58, 31, 53), // 37: idle stand
        new Rect(348,  58, 34, 52), // 38: jump leg forward
        new Rect(  3,   3, 41, 57), // 39
        new Rect( 47,   2, 32, 56), // 40
        new Rect( 82,   2, 30, 56), // 41
        new Rect(115,   3, 39, 52), // 42
        new Rect(156,   2, 40, 54), // 43
        new Rect(198,   2, 36, 54), // 44
        new Rect(237,   2, 31, 53), // 45
        new Rect(271,   2, 31, 53), // 46: walk step
        new Rect(305,   2, 31, 54), // 47: idle blink
        new Rect(339,   2, 31, 53), // 48: idle stand
        new Rect(373,   2, 31, 52), // 49
    };

    [MenuItem("Tools/Slice Sprites Only")]
    public static void SliceAll()
    {
        SliceLepTexture();
        SliceTileMapPipe();
        SliceCoinsTexture();
        SlicePineTexture();
        SliceSnailTexture();
        SliceHudAndPortal();
        SliceBackgroundTexture();
        SliceGoalDoor();
        ConfigureSfxImport();
    }

    static void SliceLepTexture()
    {
        var ti = AssetImporter.GetAtPath(LepPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + LepPath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 100f;
        ti.alphaIsTransparency = true;

        var meta = new SpriteMetaData[LepRects.Length];
        for (int i = 0; i < LepRects.Length; i++)
        {
            meta[i] = new SpriteMetaData
            {
                name = "Lep_" + i,
                rect = LepRects[i],
                alignment = (int)SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0f)
            };
        }

        ti.spritesheet = meta;
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SliceTileMapPipe()
    {
        var ti = AssetImporter.GetAtPath(TileMap1Path) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + TileMap1Path); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 27f;
        ti.alphaIsTransparency = true;
        ti.filterMode = FilterMode.Point;

        var pipeMeta = new[]
        {
            new SpriteMetaData { name = "Pipe_TopLeft",   rect = new Rect(197, 372, 27, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
            new SpriteMetaData { name = "Pipe_TopRight",  rect = new Rect(225, 372, 27, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
            new SpriteMetaData { name = "Pipe_BodyLeft",  rect = new Rect(197, 344, 27, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
            new SpriteMetaData { name = "Pipe_BodyRight", rect = new Rect(225, 344, 27, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
            new SpriteMetaData { name = "Goal_Top",       rect = new Rect(177, 484, 13, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
            new SpriteMetaData { name = "Goal_Mid",       rect = new Rect(179, 456,  9, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
            new SpriteMetaData { name = "Goal_Bot",       rect = new Rect(179, 428,  9, 27), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) },
        };

        var existing = ti.spritesheet != null ? ti.spritesheet.ToList() : new List<SpriteMetaData>();
        existing.RemoveAll(m => m.name.StartsWith("Pipe_") || m.name.StartsWith("Goal_"));
        existing.AddRange(pipeMeta);

        ti.spritesheet = existing.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SliceCoinsTexture()
    {
        var ti = AssetImporter.GetAtPath(CoinsPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + CoinsPath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 100f;
        ti.alphaIsTransparency = true;

        var meta = new List<SpriteMetaData>();
        for (int row = 0; row < 2; row++)
        {
            int unityY = (1 - row) * 54;
            for (int col = 0; col < 8; col++)
            {
                meta.Add(new SpriteMetaData
                {
                    name = "Coin_" + (row * 8 + col),
                    rect = new Rect(col * 54, unityY, 54, 54),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                });
            }
        }
        int vanishIdx = 0;
        for (int col = 8; col < 12; col++)
            meta.Add(new SpriteMetaData { name = "Coin_Vanish_" + vanishIdx++, rect = new Rect(col * 54, 54, 54, 54), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) });
        for (int col = 8; col < 11; col++)
            meta.Add(new SpriteMetaData { name = "Coin_Vanish_" + vanishIdx++, rect = new Rect(col * 54, 0, 54, 54), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) });

        ti.spritesheet = meta.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SlicePineTexture()
    {
        var ti = AssetImporter.GetAtPath(PinePath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + PinePath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 100f;
        ti.alphaIsTransparency = true;

        var meta = new SpriteMetaData[15];
        for (int col = 0; col < 8; col++)
        {
            meta[col] = new SpriteMetaData
            {
                name = "Pine_" + col,
                rect = new Rect(col * 54, 0, 54, 54),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            };
        }
        for (int col = 8; col < 15; col++)
        {
            meta[col] = new SpriteMetaData
            {
                name = "Pine_Vanish_" + (col - 8),
                rect = new Rect(col * 54, 0, 54, 54),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            };
        }

        ti.spritesheet = meta;
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SliceSnailTexture()
    {
        var ti = AssetImporter.GetAtPath(EnemiesPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + EnemiesPath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 30f;
        ti.alphaIsTransparency = true;

        var snailMeta = new[]
        {
            // Walk frames (left-facing red-shell green snail)
            new SpriteMetaData { name = "Snail_0",      rect = new Rect(  3, 710, 51, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_1",      rect = new Rect( 59, 720, 51, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_2",      rect = new Rect(  2, 642, 50, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_3",      rect = new Rect( 54, 645, 50, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_4",      rect = new Rect(423, 655, 52, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            // Stomp death / retract-into-shell frames
            new SpriteMetaData { name = "Snail_Dead_0", rect = new Rect(105, 582, 46, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_Dead_1", rect = new Rect(102, 550, 45, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_Dead_2", rect = new Rect(252, 538, 43, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_Dead_3", rect = new Rect( 40, 448, 35, 31), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
            new SpriteMetaData { name = "Snail_Dead_4", rect = new Rect(466, 479, 32, 30), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) },
        };

        var existing = ti.spritesheet != null ? ti.spritesheet.ToList() : new List<SpriteMetaData>();
        existing.RemoveAll(m => m.name.StartsWith("Snail_"));
        existing.AddRange(snailMeta);

        ti.spritesheet = existing.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SliceHudAndPortal()
    {
        var ti = AssetImporter.GetAtPath(LW3AssetsPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + LW3AssetsPath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 100f;
        ti.alphaIsTransparency = true;

        var existing = ti.spritesheet != null ? ti.spritesheet.ToList() : new List<SpriteMetaData>();
        existing.RemoveAll(m => m.name == "Lep_Head_Icon" || m.name.StartsWith("Portal_"));
        existing.Add(new SpriteMetaData { name = "Lep_Head_Icon", rect = new Rect(590, 954, 69, 68), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) });
        existing.Add(new SpriteMetaData { name = "Portal_0", rect = new Rect(340, 652, 36, 69), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) });
        existing.Add(new SpriteMetaData { name = "Portal_1", rect = new Rect(381, 652, 38, 69), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) });
        existing.Add(new SpriteMetaData { name = "Portal_2", rect = new Rect(424, 652, 37, 69), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) });
        existing.Add(new SpriteMetaData { name = "Portal_3", rect = new Rect(469, 652, 35, 68), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) });
        existing.Add(new SpriteMetaData { name = "Portal_4", rect = new Rect(512, 652, 36, 69), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) });
        existing.Add(new SpriteMetaData { name = "Portal_5", rect = new Rect(296, 650, 38, 73), alignment = (int)SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f) });

        ti.spritesheet = existing.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SliceBackgroundTexture()
    {
        var ti = AssetImporter.GetAtPath(World1BgPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + World1BgPath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 100f;
        ti.alphaIsTransparency = true;

        var existing = ti.spritesheet != null ? ti.spritesheet.ToList() : new List<SpriteMetaData>();
        existing.RemoveAll(m => m.name.StartsWith("BG_"));
        existing.Add(new SpriteMetaData { name = "BG_Hills1",     rect = new Rect(  2, 1644, 1000,  399), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) });
        existing.Add(new SpriteMetaData { name = "BG_Hills2",     rect = new Rect(  2, 1268, 1012,  372), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) });
        existing.Add(new SpriteMetaData { name = "BG_SkyRainbow", rect = new Rect(  2,  124,  640, 1144), alignment = (int)SpriteAlignment.Center, pivot = new Vector2(0.5f, 0.5f) });

        ti.spritesheet = existing.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static void SliceGoalDoor()
    {
        var ti = AssetImporter.GetAtPath(LevelSelectPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[SpriteSetup] Missing: " + LevelSelectPath); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 100f;
        ti.alphaIsTransparency = true;

        var existing = ti.spritesheet != null ? ti.spritesheet.ToList() : new List<SpriteMetaData>();
        existing.RemoveAll(m => m.name == "Goal_ArchDoor");
        existing.Add(new SpriteMetaData
        {
            name = "Goal_ArchDoor",
            rect = new Rect(190, 69, 179, 189),
            alignment = (int)SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f)
        });

        ti.spritesheet = existing.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    public static UnityEngine.Sprite EnsureWhiteSquareSprite()
    {
        EnsureFolder("Assets/Sprites");
        if (!File.Exists(WhiteSquarePath))
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16];
            for (int i = 0; i < 16; i++) px[i] = Color.white;
            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(WhiteSquarePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(WhiteSquarePath);
        }

        var ti = AssetImporter.GetAtPath(WhiteSquarePath) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 4f;
            ti.filterMode = FilterMode.Point;
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(settings);
            ti.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>(WhiteSquarePath);
    }

    public static PhysicsMaterial2D EnsureNoFrictionMaterial()
    {
        EnsureFolder("Assets/Sprites");
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(NoFrictionPath);
        if (mat == null)
        {
            mat = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(mat, NoFrictionPath);
        }
        return mat;
    }

    public static Dictionary<string, UnityEngine.Sprite> LoadSpriteMap(string path)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<UnityEngine.Sprite>()
            .ToDictionary(s => s.name, s => s);
    }

    public static UnityEngine.Sprite[] LoadNamedSprites(string path, string prefix, int count)
    {
        var map = LoadSpriteMap(path);
        var list = new List<UnityEngine.Sprite>();
        for (int i = 0; i < count; i++)
        {
            if (map.TryGetValue(prefix + i, out var s)) list.Add(s);
        }
        return list.ToArray();
    }

    public static UnityEngine.Sprite[] Pick(Dictionary<string, UnityEngine.Sprite> map, string prefix, params int[] indices)
    {
        var list = new List<UnityEngine.Sprite>();
        foreach (int idx in indices)
        {
            string key = prefix + idx;
            if (map.TryGetValue(key, out var s)) list.Add(s);
            else Debug.LogWarning("[SpriteSetup] Missing sprite: " + key);
        }
        return list.ToArray();
    }

    public static Font LoadFont() => AssetDatabase.LoadAssetAtPath<Font>(FontPath);
    public static Font LoadUiFont() => AssetDatabase.LoadAssetAtPath<Font>(InterFontPath);
    public static AudioClip LoadAudio(string path) => AssetDatabase.LoadAssetAtPath<AudioClip>(path);

    static void ConfigureSfxImport()
    {
        foreach (var path in new[] { CoinSfxPath, HitSfxPath, JumpSfxPath, WinSfxPath, GameOverSfxPath })
        {
            var ai = AssetImporter.GetAtPath(path) as AudioImporter;
            if (ai == null) continue;
            var settings = ai.defaultSampleSettings;
            if (settings.loadType != AudioClipLoadType.DecompressOnLoad)
            {
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                ai.defaultSampleSettings = settings;
                ai.SaveAndReimport();
            }
        }
    }

    public static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, name);
    }
}
