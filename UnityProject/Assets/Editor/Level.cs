using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelSetup
{
    [MenuItem("Tools/Setup Lep 2D Character")]
    public static void Run()
    {
        SpriteSetup.SliceAll();
        var whiteSprite = SpriteSetup.EnsureWhiteSquareSprite();
        var noFriction = SpriteSetup.EnsureNoFrictionMaterial();
        var lepSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.LepPath);
        var pipeSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.TileMap1Path);
        var coinFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.CoinsPath, "Coin_", 16);
        var coinVanishFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.CoinsPath, "Coin_Vanish_", 7);
        var pineFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.PinePath, "Pine_", 8);
        var pineVanishFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.PinePath, "Pine_Vanish_", 7);
        var snailWalk = SpriteSetup.LoadNamedSprites(SpriteSetup.EnemiesPath, "Snail_", 5);
        var snailDead = SpriteSetup.LoadNamedSprites(SpriteSetup.EnemiesPath, "Snail_Dead_", 5);
        var bgSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.World1BgPath);
        var doorSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.LevelSelectPath);
        doorSprites.TryGetValue("Goal_ArchDoor", out var goalDoorSprite);
        var customFont = SpriteSetup.LoadFont();

        SetupMenuScene();
        SetupGameScene(lepSprites, pipeSprites, coinFrames, coinVanishFrames, pineFrames, pineVanishFrames, snailWalk, snailDead, goalDoorSprite, bgSprites, customFont, whiteSprite, noFriction);
        SetupBuildSettings();
        // Mở sẵn MenuScene để bấm Play là vào thẳng màn hình Main Menu
        EditorSceneManager.OpenScene("Assets/Scenes/MenuScene.unity", OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[LevelSetup] Done building GameScene and MenuScene (active: MenuScene).");
    }

    [MenuItem("Tools/Upgrade Existing Level Layout (Keep Map)")]
    public static void UpgradeExistingLayout()
    {
        SpriteSetup.SliceAll();
        var lepSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.LepPath);
        var coinFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.CoinsPath, "Coin_", 16);
        var coinVanishFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.CoinsPath, "Coin_Vanish_", 7);
        var pineFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.PinePath, "Pine_", 8);
        var pineVanishFrames = SpriteSetup.LoadNamedSprites(SpriteSetup.PinePath, "Pine_Vanish_", 7);
        var snailWalk = SpriteSetup.LoadNamedSprites(SpriteSetup.EnemiesPath, "Snail_", 5);
        var snailDead = SpriteSetup.LoadNamedSprites(SpriteSetup.EnemiesPath, "Snail_Dead_", 5);
        var bgSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.World1BgPath);
        var doorSprites = SpriteSetup.LoadSpriteMap(SpriteSetup.LevelSelectPath);
        doorSprites.TryGetValue("Goal_ArchDoor", out var goalDoorSprite);

        SetupMenuScene();

        string scenePath = "Assets/Scenes/GameScene.unity";
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // 1. GameManager HUD icons & fonts
        var gm = Object.FindObjectOfType<GameManager>();
        if (gm != null)
        {
            var customFont = SpriteSetup.LoadFont();
            var uiFont = SpriteSetup.LoadUiFont();
            if (customFont != null) gm.font = customFont;
            if (uiFont != null) gm.uiFont = uiFont;
            var hudMap = SpriteSetup.LoadSpriteMap(SpriteSetup.LW3AssetsPath);
            if (hudMap.TryGetValue("Lep_Head_Icon", out var headIcon)) gm.livesIcon = headIcon;
            if (coinFrames != null && coinFrames.Length > 6) gm.scoreIcon = coinFrames[6];
            EditorUtility.SetDirty(gm);
        }

        // 2. AudioManager (World_1.mp3 + 5 SFX + 50% master volume)
        var am = Object.FindObjectOfType<AudioManager>();
        if (am == null) am = new GameObject("AudioManager").AddComponent<AudioManager>();
        AssignAudio(am, SpriteSetup.World1MusicPath);

        // 3. Upgrade all Collectible (Coin & Pine) in place
        foreach (var col in Object.FindObjectsOfType<Collectible>())
        {
            bool isPine = col.name.StartsWith("Pine") || col.points == 5;
            col.frames = isPine ? pineFrames : coinFrames;
            col.vanishFrames = isPine ? pineVanishFrames : coinVanishFrames;
            col.fps = 12f;
            col.vanishFps = 18f;
            var sr = col.GetComponent<SpriteRenderer>();
            if (sr != null && col.frames != null && col.frames.Length > 0)
            {
                sr.sprite = col.frames[Mathf.Min(6, col.frames.Length - 1)];
                sr.color = Color.white;
            }
            EditorUtility.SetDirty(col);
        }

        // 4. Upgrade all EnemyPatrol in place
        foreach (var ep in Object.FindObjectsOfType<EnemyPatrol>())
        {
            ep.walkFrames = snailWalk;
            ep.deathFrames = snailDead;
            var sr = ep.GetComponent<SpriteRenderer>();
            if (sr != null && snailWalk != null && snailWalk.Length > 0)
            {
                sr.sprite = snailWalk[0];
                sr.color = Color.white;
            }
            EditorUtility.SetDirty(ep);
        }

        // 5. Ensure Player has Hat child
        var pc = Object.FindObjectOfType<PlayerController>();
        if (pc != null && pc.transform.Find("Hat") == null && lepSprites.TryGetValue("Lep_0", out var hatSprite))
        {
            var psr = pc.GetComponent<SpriteRenderer>();
            float topY = (psr != null && psr.sprite != null) ? psr.sprite.bounds.max.y : 0.53f;
            var hat = new GameObject("Hat");
            hat.transform.SetParent(pc.transform, false);
            hat.transform.localPosition = new Vector3(0f, topY - 0.10f, 0f);
            var hsr = hat.AddComponent<SpriteRenderer>();
            hsr.sprite = hatSprite;
            hsr.sortingOrder = 6;
            EditorUtility.SetDirty(pc);
        }

        // 6. Add Background parallax if missing
        if (Object.FindObjectOfType<Background>() == null)
        {
            var bgRoot = new GameObject("Background");
            var bgComp = bgRoot.AddComponent<Background>();
            bgComp.cam = Camera.main != null ? Camera.main.transform : null;
            if (bgSprites.TryGetValue("BG_SkyRainbow", out var skySp))
            {
                var skyLayer = new GameObject("SkyLayer");
                skyLayer.transform.SetParent(bgRoot.transform, false);
                skyLayer.transform.position = new Vector3(0f, 0.2f, 10f);
                skyLayer.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
                float skyScale = 22f / skySp.bounds.size.y;
                skyLayer.transform.localScale = new Vector3(skyScale, skyScale, 1f);
                var ssr = skyLayer.AddComponent<SpriteRenderer>();
                ssr.sprite = skySp;
                ssr.sortingOrder = -100;
                bgComp.skyLayer = skyLayer.transform;
                bgComp.skyParallax = 1f;
            }
        }

        EditorSceneManager.SaveScene(scene, scenePath);
        EditorSceneManager.OpenScene("Assets/Scenes/MenuScene.unity", OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log("[LevelSetup] Upgraded existing feat/level-1 layout with AudioManager, HUD, SFX, Snail, Coin/Pine animations, and Background.");
    }

    static void SetupGameScene(
        Dictionary<string, Sprite> lepSprites,
        Dictionary<string, Sprite> pipeSprites,
        Sprite[] coinFrames,
        Sprite[] coinVanishFrames,
        Sprite[] pineFrames,
        Sprite[] pineVanishFrames,
        Sprite[] snailWalk,
        Sprite[] snailDead,
        Sprite goalDoorSprite,
        Dictionary<string, Sprite> bgSprites,
        Font customFont,
        Sprite whiteSprite,
        PhysicsMaterial2D noFriction)
    {
        SpriteSetup.EnsureFolder("Assets/Scenes");
        string scenePath = "Assets/Scenes/GameScene.unity";
        Scene scene = File.Exists(scenePath)
            ? EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var idle = SpriteSetup.Pick(lepSprites, "Lep_", 26, 37, 47, 48);
        var walk = SpriteSetup.Pick(lepSprites, "Lep_", 14, 24, 28, 34, 35, 46);
        var jump = SpriteSetup.Pick(lepSprites, "Lep_", 36, 38);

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

        var gm = gameObj.GetComponent<GameManager>();
        if (gm != null)
        {
            if (customFont != null) gm.font = customFont;
            var uiFont = SpriteSetup.LoadUiFont();
            if (uiFont != null) gm.uiFont = uiFont;
            var hudMap = SpriteSetup.LoadSpriteMap(SpriteSetup.LW3AssetsPath);
            if (hudMap.TryGetValue("Lep_Head_Icon", out var headIcon)) gm.livesIcon = headIcon;
            if (coinFrames != null && coinFrames.Length > 6) gm.scoreIcon = coinFrames[6];
            EditorUtility.SetDirty(gm);
        }

        // AudioManager phát nhạc nền World_1.mp3 + 5 SFX khi chạy map
        var am = Object.FindObjectOfType<AudioManager>();
        if (am == null)
        {
            var amObj = new GameObject("AudioManager");
            am = amObj.AddComponent<AudioManager>();
        }
        AssignAudio(am, SpriteSetup.World1MusicPath);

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

        void CreatePickup(string n, Color c, float x, float bottom, int pts, Sprite[] animFrames = null, Sprite[] vanish = null)
        {
            var g = NewChild(n);
            var sr = g.AddComponent<SpriteRenderer>();
            Sprite baseSprite = (animFrames != null && animFrames.Length > 0)
                ? animFrames[Mathf.Min(6, animFrames.Length - 1)]
                : whiteSprite;
            sr.sprite = baseSprite;
            sr.color = (animFrames != null && animFrames.Length > 0) ? Color.white : c;
            sr.sortingOrder = 2;
            float k = 0.7f / baseSprite.bounds.size.y;
            g.transform.localScale = new Vector3(k, k, 1f);
            g.transform.position = new Vector3(x, bottom - baseSprite.bounds.min.y * k, 0f);
            var bc = g.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = baseSprite.bounds.size * 1.2f;
            bc.offset = baseSprite.bounds.center;
            var col = g.AddComponent<Collectible>();
            col.points = pts;
            if (animFrames != null && animFrames.Length > 0) { col.frames = animFrames; col.fps = 12f; }
            if (vanish != null && vanish.Length > 0) { col.vanishFrames = vanish; col.vanishFps = 18f; }
        }

        void CreateEnemy(string n, float x, float l, float r)
        {
            var g = NewChild(n);
            var sr = g.AddComponent<SpriteRenderer>();
            Sprite baseSprite = (snailWalk != null && snailWalk.Length > 0) ? snailWalk[0] : whiteSprite;
            sr.sprite = baseSprite;
            sr.color = (snailWalk != null && snailWalk.Length > 0) ? Color.white : new Color(0.55f, 0.25f, 0.1f);
            sr.sortingOrder = 3;
            float k = 0.85f / baseSprite.bounds.size.y;
            g.transform.localScale = new Vector3(k, k, 1f);
            g.transform.position = new Vector3(x, GroundTop - baseSprite.bounds.min.y * k, 0f);
            var rb = g.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var bc = g.AddComponent<BoxCollider2D>();
            bc.size = baseSprite.bounds.size * 0.85f;
            bc.offset = baseSprite.bounds.center;
            var e = g.AddComponent<EnemyPatrol>();
            e.left = l;
            e.right = r;
            e.walkFrames = snailWalk;
            e.deathFrames = snailDead;
        }

        void CreatePipe(string n, float cx, float bottomY, int heightTiles)
        {
            if (!pipeSprites.TryGetValue("Pipe_TopLeft", out var tl) ||
                !pipeSprites.TryGetValue("Pipe_TopRight", out var tr) ||
                !pipeSprites.TryGetValue("Pipe_BodyLeft", out var bl) ||
                !pipeSprites.TryGetValue("Pipe_BodyRight", out var br))
            {
                Debug.LogWarning("[LevelSetup] Pipe sprites missing from TileMap_1.png");
                return;
            }

            float tw = tl.bounds.size.x;
            float th = tl.bounds.size.y;
            float totalH = heightTiles * th;

            var pipe = NewChild(n);
            pipe.transform.position = new Vector3(cx, bottomY + totalH / 2f, 0f);
            pipe.AddComponent<BoxCollider2D>().size = new Vector2(tw * 2f * 0.9f, totalH);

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
            CreatePickup("Coin_" + i, new Color(1f, 0.85f, 0.1f), coins[i, 0], coins[i, 1], 10, coinFrames, coinVanishFrames);

        // Quả thông (+5)
        float[] pines = { -3, 10.5f, 24, 36, 41, 55, 61 };
        for (int i = 0; i < pines.Length; i++)
            CreatePickup("Pine_" + i, new Color(0.15f, 0.5f, 0.2f), pines[i], GroundTop + 0.1f, 5, pineFrames, pineVanishFrames);

        // Quái tuần tra
        CreateEnemy("Enemy_0", 24, 19f, 29f);
        CreateEnemy("Enemy_1", 40, 35f, 45f);

        // Ống cống kiểu Mario
        CreatePipe("Pipe_0", 5.5f, GroundTop, 2);

        // Đích (Cổng vòm gỗ cỏ ba lá từ LevelSelect.png + hiệu ứng pháo sáng)
        var goal = NewChild("Goal");
        Sprite doorSp = goalDoorSprite != null ? goalDoorSprite : whiteSprite;
        // Sprite trong atlas xoay ngang (đế cỏ bên trái) -> xoay +90 độ Z để đứng thẳng trên mặt đất
        float doorH = 2.6f;
        float gk = doorH / doorSp.bounds.size.x;
        float doorW = doorSp.bounds.size.y * gk;
        goal.transform.position = new Vector3(65f, GroundTop + doorH * 0.5f - 0.15f, 0f);

        var doorVisual = new GameObject("Visual");
        doorVisual.transform.SetParent(goal.transform, false);
        doorVisual.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
        doorVisual.transform.localScale = new Vector3(gk, gk, 1f);
        var gsr = doorVisual.AddComponent<SpriteRenderer>();
        gsr.sprite = doorSp;
        gsr.sortingOrder = 1;

        var gbc = goal.AddComponent<BoxCollider2D>();
        gbc.isTrigger = true;
        gbc.size = new Vector2(doorW * 0.65f, doorH * 0.85f);

        SpriteRenderer sparkleSr = null;
        if (coinVanishFrames != null && coinVanishFrames.Length > 0)
        {
            var sparkle = new GameObject("Sparkle");
            sparkle.transform.SetParent(goal.transform, false);
            sparkle.transform.localPosition = Vector3.zero;
            sparkle.transform.localScale = new Vector3(3f, 3f, 1f);
            sparkleSr = sparkle.AddComponent<SpriteRenderer>();
            sparkleSr.sprite = coinVanishFrames[0];
            sparkleSr.sortingOrder = 4;
            sparkleSr.enabled = false;
        }

        var gz = goal.AddComponent<GoalZone>();
        gz.portalSr = gsr;
        gz.sparkleSr = sparkleSr;
        gz.sparkleFrames = coinVanishFrames;

        // Background (Parallax từ LW3_World01-hd.png)
        var oldBg = GameObject.Find("Background");
        if (oldBg != null) Object.DestroyImmediate(oldBg);

        var bgRoot = new GameObject("Background");
        var bgComp = bgRoot.AddComponent<Background>();
        bgComp.cam = Camera.main != null ? Camera.main.transform : null;

        if (bgSprites.TryGetValue("BG_SkyRainbow", out var skySp))
        {
            var skyLayer = new GameObject("SkyLayer");
            skyLayer.transform.SetParent(bgRoot.transform, false);
            skyLayer.transform.position = new Vector3(0f, 0.2f, 10f);
            // BG_SkyRainbow trong atlas bị xoay ngang nên xoay -90 độ Z để cầu vồng & trời hướng lên trên
            skyLayer.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
            float skyScale = 22f / skySp.bounds.size.y;
            skyLayer.transform.localScale = new Vector3(skyScale, skyScale, 1f);
            var ssr = skyLayer.AddComponent<SpriteRenderer>();
            ssr.sprite = skySp;
            ssr.sortingOrder = -100;
            bgComp.skyLayer = skyLayer.transform;
            bgComp.skyParallax = 1f;
        }

        Transform BuildHillLayer(string layerName, Sprite hillSp, float yPos, float height, int order, float spanStart, float spanEnd)
        {
            if (hillSp == null) return null;
            var layer = new GameObject(layerName);
            layer.transform.SetParent(bgRoot.transform, false);
            layer.transform.position = new Vector3(0f, yPos, 5f);
            float scale = height / hillSp.bounds.size.y;
            float tileW = hillSp.bounds.size.x * scale;
            int idx = 0;
            for (float x = spanStart; x <= spanEnd; x += tileW - 0.04f)
            {
                var tile = new GameObject(layerName + "_" + idx);
                tile.transform.SetParent(layer.transform, false);
                tile.transform.localPosition = new Vector3(x, 0f, 0f);
                tile.transform.localScale = new Vector3(scale, scale, 1f);
                var sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = hillSp;
                sr.flipX = (idx % 2 == 1); // Lật đối xứng các mảnh xen kẽ để nối đồi mượt không bị đường cắt
                sr.sortingOrder = order;
                idx++;
            }
            return layer.transform;
        }

        if (bgSprites.TryGetValue("BG_Hills2", out var hills2))
            bgComp.farHillsLayer = BuildHillLayer("FarHillsLayer", hills2, -1.2f, 5.2f, -90, -18f, 90f);

        if (bgSprites.TryGetValue("BG_Hills1", out var hills1))
            bgComp.nearHillsLayer = BuildHillLayer("NearHillsLayer", hills1, -2.2f, 5.0f, -80, -18f, 90f);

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

        if (lepSprites.TryGetValue("Lep_0", out var hatSprite))
        {
            var hat = new GameObject("Hat");
            hat.transform.SetParent(player.transform, false);
            hat.transform.localPosition = new Vector3(0f, firstSprite.bounds.max.y - 0.10f, 0f);
            var hsr = hat.AddComponent<SpriteRenderer>();
            hsr.sprite = hatSprite;
            hsr.sortingOrder = 6;
        }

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
        Scene scene = File.Exists(scenePath)
            ? EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        if (Object.FindObjectOfType<MenuController>() == null)
            new GameObject("Menu").AddComponent<MenuController>();

        var am = Object.FindObjectOfType<AudioManager>();
        if (am == null) am = new GameObject("AudioManager").AddComponent<AudioManager>();
        AssignAudio(am, SpriteSetup.MenuMusicPath);

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    static void AssignAudio(AudioManager am, string bgmPath)
    {
        am.masterVolume = 0.5f;
        var bgm = SpriteSetup.LoadAudio(bgmPath);
        if (bgm != null) am.bgm = bgm;
        var coin = SpriteSetup.LoadAudio(SpriteSetup.CoinSfxPath);
        if (coin != null) am.coin = coin;
        var hit = SpriteSetup.LoadAudio(SpriteSetup.HitSfxPath);
        if (hit != null) am.hit = hit;
        var jump = SpriteSetup.LoadAudio(SpriteSetup.JumpSfxPath);
        if (jump != null) am.jump = jump;
        var win = SpriteSetup.LoadAudio(SpriteSetup.WinSfxPath);
        if (win != null) am.win = win;
        var gameOver = SpriteSetup.LoadAudio(SpriteSetup.GameOverSfxPath);
        if (gameOver != null) am.gameOver = gameOver;
        EditorUtility.SetDirty(am);
    }

    static void SetupBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
        };
    }
}
