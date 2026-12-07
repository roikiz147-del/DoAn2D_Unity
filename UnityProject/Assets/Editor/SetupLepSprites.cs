using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupLepSprites
{
    const string LepPath = "Assets/Leps_World/Images/Lep.png";
    const string TileMap1Path = "Assets/Leps_World/Images/TileMap_1.png";
    const string WhiteSquarePath = "Assets/Sprites/WhiteSquare.png";
    const string NoFrictionPath = "Assets/Sprites/NoFriction.physicsMaterial2D";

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

    [MenuItem("Tools/Setup Lep 2D Character")]
    public static void Run()
    {
        SliceLepTexture();
        SliceTileMapPipe();
        var whiteSprite = EnsureWhiteSquareSprite();
        var noFriction = EnsureNoFrictionMaterial();
        var sprites = LoadLepSpriteMap();
        var pipeSprites = LoadPipeSpriteMap();
        SetupGameScene(sprites, pipeSprites, whiteSprite, noFriction);
        SetupMenuScene();
        SetupBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SetupLepSprites] Done slicing Lep.png, TileMap_1.png pipe, and building all level objects in GameScene.");
    }

    static void SliceLepTexture()
    {
        var ti = AssetImporter.GetAtPath(LepPath) as TextureImporter;
        if (ti == null)
        {
            Debug.LogError("[SetupLepSprites] Could not find TextureImporter at " + LepPath);
            return;
        }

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
        if (ti == null)
        {
            Debug.LogError("[SetupLepSprites] Could not find TextureImporter at " + TileMap1Path);
            return;
        }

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
        };

        var existing = ti.spritesheet != null ? ti.spritesheet.ToList() : new List<SpriteMetaData>();
        existing.RemoveAll(m => m.name.StartsWith("Pipe_"));
        existing.AddRange(pipeMeta);

        ti.spritesheet = existing.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();
    }

    static Sprite EnsureWhiteSquareSprite()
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

        return AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSquarePath);
    }

    static PhysicsMaterial2D EnsureNoFrictionMaterial()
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

    static Dictionary<string, Sprite> LoadLepSpriteMap()
    {
        return AssetDatabase.LoadAllAssetsAtPath(LepPath)
            .OfType<Sprite>()
            .ToDictionary(s => s.name, s => s);
    }

    static Dictionary<string, Sprite> LoadPipeSpriteMap()
    {
        return AssetDatabase.LoadAllAssetsAtPath(TileMap1Path)
            .OfType<Sprite>()
            .ToDictionary(s => s.name, s => s);
    }

    static Sprite[] Pick(Dictionary<string, Sprite> map, params int[] indices)
    {
        var list = new List<Sprite>();
        foreach (int idx in indices)
        {
            string key = "Lep_" + idx;
            if (map.TryGetValue(key, out var s)) list.Add(s);
            else Debug.LogWarning("[SetupLepSprites] Missing sprite: " + key);
        }
        return list.ToArray();
    }

    static void SetupGameScene(Dictionary<string, Sprite> sprites, Dictionary<string, Sprite> pipeSprites, Sprite whiteSprite, PhysicsMaterial2D noFriction)
    {
        EnsureFolder("Assets/Scenes");
        string scenePath = "Assets/Scenes/GameScene.unity";
        Scene scene = File.Exists(scenePath)
            ? EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var idle = Pick(sprites, 26, 37, 47, 48);
        var walk = Pick(sprites, 14, 24, 28, 34, 35, 46);
        var jump = Pick(sprites, 36, 38);

        var lb = Object.FindObjectOfType<LevelBuilder>();
        GameObject gameObj;
        if (lb == null)
        {
            gameObj = new GameObject("Game");
            gameObj.AddComponent<GameManager>();
            lb = gameObj.GetComponent<LevelBuilder>();
        }
        else
        {
            gameObj = lb.gameObject;
            if (gameObj.GetComponent<GameManager>() == null)
                gameObj.AddComponent<GameManager>();
        }
        lb.idle = idle;
        lb.walk = walk;
        lb.jump = jump;
        EditorUtility.SetDirty(lb);

        // Xóa Level cũ nếu có để dựng lại sạch sẽ
        var oldLevel = GameObject.Find("Level");
        if (oldLevel != null) Object.DestroyImmediate(oldLevel);

        var root = new GameObject("Level").transform;
        const float GroundTop = -4f;

        GameObject NewChild(string n)
        {
            var g = new GameObject(n);
            g.transform.SetParent(root, false);
            return g;
        }

        void CreateBlock(string n, float cx, float top, float w, float h, Color c)
        {
            var g = NewChild(n);
            g.transform.position = new Vector3(cx, top - h / 2f, 0f);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = whiteSprite;
            sr.color = c;
            sr.sortingOrder = 0;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(w, h);
            g.AddComponent<BoxCollider2D>().size = new Vector2(w, h);
        }

        void CreateWall(string n, float x)
        {
            var g = NewChild(n);
            g.transform.position = new Vector3(x, 0f, 0f);
            g.AddComponent<BoxCollider2D>().size = new Vector2(1f, 40f);
        }

        void CreatePickup(string n, Color c, float x, float bottom, int pts)
        {
            var g = NewChild(n);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = whiteSprite;
            sr.color = c;
            sr.sortingOrder = 2;
            float k = 0.7f / whiteSprite.bounds.size.y;
            g.transform.localScale = new Vector3(k, k, 1f);
            g.transform.position = new Vector3(x, bottom - whiteSprite.bounds.min.y * k, 0f);
            var bc = g.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = whiteSprite.bounds.size * 1.2f;
            bc.offset = whiteSprite.bounds.center;
            g.AddComponent<Collectible>().points = pts;
        }

        void CreateEnemy(string n, float x, float l, float r)
        {
            var g = NewChild(n);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = whiteSprite;
            sr.color = new Color(0.55f, 0.25f, 0.1f);
            sr.sortingOrder = 3;
            float k = 1f / whiteSprite.bounds.size.y;
            g.transform.localScale = new Vector3(k, k, 1f);
            g.transform.position = new Vector3(x, GroundTop - whiteSprite.bounds.min.y * k, 0f);
            var rb = g.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var bc = g.AddComponent<BoxCollider2D>();
            bc.size = whiteSprite.bounds.size * 0.9f;
            bc.offset = whiteSprite.bounds.center;
            var e = g.AddComponent<EnemyPatrol>();
            e.left = l;
            e.right = r;
        }

        void CreatePipe(string n, float cx, float bottomY, int heightTiles)
        {
            if (!pipeSprites.TryGetValue("Pipe_TopLeft", out var tl) ||
                !pipeSprites.TryGetValue("Pipe_TopRight", out var tr) ||
                !pipeSprites.TryGetValue("Pipe_BodyLeft", out var bl) ||
                !pipeSprites.TryGetValue("Pipe_BodyRight", out var br))
            {
                Debug.LogWarning("[SetupLepSprites] Pipe sprites missing from TileMap_1.png");
                return;
            }

            float tw = tl.bounds.size.x;
            float th = tl.bounds.size.y;
            float totalH = heightTiles * th;

            var pipe = NewChild(n);
            pipe.transform.position = new Vector3(cx, bottomY + totalH / 2f, 0f);

            var bc = pipe.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(tw * 2f * 0.9f, totalH);

            void AddPart(string partName, Sprite s, float lx, float ly)
            {
                var p = new GameObject(partName);
                p.transform.SetParent(pipe.transform, false);
                p.transform.localPosition = new Vector3(lx, ly, 0f);
                var sr = p.AddComponent<SpriteRenderer>();
                sr.sprite = s;
                sr.sortingOrder = 1;
            }

            for (int row = 0; row < heightTiles; row++)
            {
                bool isTop = (row == heightTiles - 1);
                float ly = -totalH / 2f + th * (row + 0.5f);
                AddPart(isTop ? "TopLeft" : "BodyLeft_" + row, isTop ? tl : bl, -tw * 0.5f, ly);
                AddPart(isTop ? "TopRight" : "BodyRight_" + row, isTop ? tr : br, tw * 0.5f, ly);
            }
        }

        // Mặt đất: 4 đoạn
        float[,] seg = { { -8, 14 }, { 17.5f, 30 }, { 33.5f, 46 }, { 49.5f, 68 } };
        for (int i = 0; i < 4; i++)
            CreateBlock("Ground_" + i, (seg[i, 0] + seg[i, 1]) / 2f, GroundTop, seg[i, 1] - seg[i, 0], 2f, new Color(0.45f, 0.3f, 0.15f));

        // Bệ nhảy: 9 bệ
        float[,] pl = {
            { 3, -2, 3 }, { 8, -2, 3 }, { 12.5f, -0.5f, 3 },
            { 22, -2, 3 }, { 27, -0.5f, 3 },
            { 38, -2, 3 }, { 43, -0.5f, 3 },
            { 54, -2, 3 }, { 59, -0.5f, 3 }
        };
        for (int i = 0; i < pl.GetLength(0); i++)
            CreateBlock("Platform_" + i, pl[i, 0], pl[i, 1], pl[i, 2], 0.6f, new Color(0.8f, 0.5f, 0.2f));

        CreateWall("WallLeft", -8.5f);
        CreateWall("WallRight", 68.5f);

        // Xu (+10)
        float[,] coins = {
            { 3, -1.7f }, { 8, -1.7f }, { 12.5f, -0.2f }, { 22, -1.7f }, { 27, -0.2f },
            { 38, -1.7f }, { 43, -0.2f }, { 54, -1.7f }, { 59, -0.2f }, { 15.75f, -1.5f }
        };
        for (int i = 0; i < coins.GetLength(0); i++)
            CreatePickup("Coin_" + i, new Color(1f, 0.85f, 0.1f), coins[i, 0], coins[i, 1], 10);

        // Quả thông (+5)
        float[] pines = { -3, 10.5f, 24, 36, 41, 55, 61 };
        for (int i = 0; i < pines.Length; i++)
            CreatePickup("Pine_" + i, new Color(0.15f, 0.5f, 0.2f), pines[i], GroundTop + 0.1f, 5);

        // Quái tuần tra
        CreateEnemy("Enemy_0", 24, 19f, 29f);
        CreateEnemy("Enemy_1", 40, 35f, 45f);

        // Ống cống kiểu Mario (lấy từ Assets/Leps_World/Images/TileMap_1.png)
        CreatePipe("Pipe_0", 5.5f, GroundTop, 2);

        // Đích
        var goal = NewChild("Goal");
        var gsr = goal.AddComponent<SpriteRenderer>();
        gsr.sprite = whiteSprite;
        gsr.color = new Color(1f, 0.9f, 0.2f);
        gsr.sortingOrder = 1;
        float gk = 3f / whiteSprite.bounds.size.y;
        goal.transform.localScale = new Vector3(gk * 0.35f, gk, 1f);
        goal.transform.position = new Vector3(65f, GroundTop - whiteSprite.bounds.min.y * gk, 0f);
        var gbc = goal.AddComponent<BoxCollider2D>();
        gbc.isTrigger = true;
        gbc.size = whiteSprite.bounds.size;
        gbc.offset = whiteSprite.bounds.center;
        goal.AddComponent<GoalZone>();

        // Nhân vật chính (Lep)
        var player = NewChild("Player");
        var psr = player.AddComponent<SpriteRenderer>();
        var firstSprite = idle.Length > 0 ? idle[0] : whiteSprite;
        psr.sprite = firstSprite;
        psr.sortingOrder = 5;
        float pk = 1.2f / firstSprite.bounds.size.y;
        player.transform.localScale = new Vector3(pk, pk, 1f);
        player.transform.position = new Vector3(0f, GroundTop - firstSprite.bounds.min.y * pk + 0.05f, 0f);

        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var bc = player.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(firstSprite.bounds.size.x * 0.7f, firstSprite.bounds.size.y * 0.95f);
        bc.offset = firstSprite.bounds.center;
        bc.sharedMaterial = noFriction;

        var pc = player.AddComponent<PlayerController>();
        pc.idle = idle;
        pc.walk = walk;
        pc.jump = jump;

        // CameraFollow
        var cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.75f, 1f);
            var cf = cam.GetComponent<CameraFollow>();
            if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
            cf.target = player.transform;
            EditorUtility.SetDirty(cam.gameObject);
        }

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    static void SetupMenuScene()
    {
        string scenePath = "Assets/Scenes/MenuScene.unity";
        if (File.Exists(scenePath)) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var menuObj = new GameObject("Menu");
        menuObj.AddComponent<MenuController>();
        EditorSceneManager.SaveScene(scene, scenePath);
    }

    static void SetupBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
        };
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, name);
    }
}
