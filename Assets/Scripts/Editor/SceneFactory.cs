using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace CrystalQuest.Editor
{
    /// <summary>
    /// Builds the three scenes (MainMenu / Level 1 / Level 2) entirely in
    /// code: tilemap ground from segments, prefab placements, 2D lights,
    /// parallax backgrounds, particle ambience and the full UI canvas.
    /// </summary>
    public static class SceneFactory
    {
        private static TMPro.TMP_FontAsset Font => PrefabFactory.UiFont;

        private class Managers
        {
            public GameManager Game;
            public AudioManager Audio;
            public UIManager Ui;
        }

        // ------------------------------------------------------------------
        // Audio assignment shared by every scene
        // ------------------------------------------------------------------
        private static void AssignAudioClips(AudioManager audio)
        {
            audio.coinSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_coin.ogg");
            audio.gemSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_gem.ogg");
            audio.jumpSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_jump.ogg");
            audio.springSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_bump.ogg");
            audio.stompSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_disappear.ogg");
            audio.hurtSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_hurt.ogg");
            audio.healSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_magic.ogg");
            audio.shootSfx = AssetFinder.LoadClip(AssetFinder.SfxFolder, "sfx_throw.ogg");
            audio.uiClickSfx = AssetFinder.LoadClip(AssetFinder.AudioUiFolder, "click.ogg");
            audio.winSfx = AssetFinder.LoadClip(AssetFinder.AudioUiFolder, "win_jingle.ogg");
            audio.loseSfx = AssetFinder.LoadClip(AssetFinder.AudioUiFolder, "lose_jingle.ogg");
        }

        private static AudioManager CreateAudioManager()
        {
            var go = new GameObject("AudioManager");
            var audio = go.AddComponent<AudioManager>();
            AssignAudioClips(audio);
            return audio;
        }

        // ------------------------------------------------------------------
        // UI helpers
        // ------------------------------------------------------------------
        private static GameObject CreateCanvas()
        {
            var root = new GameObject("Canvas");
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        private static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<UnityEngine.EventSystems.EventSystem>();
            go.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        private static RectTransform MakeRect(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static RectTransform Stretch(Transform parent, string name)
        {
            var rt = MakeRect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static TextMeshProUGUI MakeText(Transform parent, string name, string text,
            float fontSize, Color color, Vector2 pos, Vector2 size, bool wrap = false)
        {
            var rt = MakeRect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (Font != null) tmp.font = Font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = wrap;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static Image MakeImage(Transform parent, string name, Sprite sprite, Color color,
            Vector2 pos, Vector2 size, Vector2 anchor = default)
        {
            if (anchor == default) anchor = new Vector2(0.5f, 0.5f);
            var rt = MakeRect(parent, name, anchor, anchor, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Button MakeButton(Transform parent, string name, string label,
            Vector2 pos, Vector2 size, string spriteName = "button_rectangle_depth_flat")
        {
            var rt = MakeRect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = AssetFinder.SpriteByName(spriteName);
            img.type = Image.Type.Sliced;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;

            var textRt = Stretch(rt, "Label");
            var tmp = textRt.gameObject.AddComponent<TextMeshProUGUI>();
            if (Font != null) tmp.font = Font;
            tmp.text = label;
            tmp.fontSize = 30;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return button;
        }

        private static GameObject MakeOverlayPanel(Transform canvasParent, string name, string title)
        {
            var panel = Stretch(canvasParent, name).gameObject;
            var bg = panel.AddComponent<Image>();
            bg.color = new Color(0.02f, 0.03f, 0.08f, 0.82f);

            var cardRt = MakeRect(panel.transform, "Card", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(640, 520));
            var card = cardRt.gameObject.AddComponent<Image>();
            card.sprite = AssetFinder.SpriteByName("button_rectangle_depth_flat");
            card.type = Image.Type.Sliced;
            card.color = new Color(0.16f, 0.2f, 0.34f, 0.97f);

            MakeText(panel.transform, "Title", title, 52, Color.white,
                new Vector2(0, 180), new Vector2(760, 80));
            panel.SetActive(false);
            return panel;
        }

        private static Managers CreateManagers(AudioClip levelMusic, string nextScene, int coinsToWin, string levelDisplay)
        {
            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();
            gm.nextSceneName = nextScene;
            gm.coinsToWin = coinsToWin;
            gm.levelMusic = levelMusic;

            var audio = CreateAudioManager();

            var uiGo = new GameObject("UIManager");
            var ui = uiGo.AddComponent<UIManager>();
            return new Managers { Game = gm, Audio = audio, Ui = ui };
        }

        private static void BuildGameplayUI(Managers managers, string levelDisplay, bool isFinalLevel)
        {
            var canvas = CreateCanvas();
            var ui = managers.Ui;

            // --- HUD ---
            var hud = new GameObject("HUD");
            hud.transform.SetParent(canvas.transform);
            MakeRect(hud.transform, "HUDRoot", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            ui.hudPanel = hud.transform.GetChild(0).gameObject;

            var coinIcon = MakeImage(ui.hudPanel.transform, "CoinIcon",
                AssetFinder.SpriteByName("hud_coin"), Color.white,
                new Vector2(95, -48), new Vector2(52, 52), new Vector2(0f, 1f));
            coinIcon.raycastTarget = false;
            ui.coinsText = MakeText(ui.hudPanel.transform, "CoinsText", "0 / 0", 38, Color.white,
                new Vector2(185, -48), new Vector2(190, 56));
            ui.coinsText.alignment = TextAlignmentOptions.Left;
            var coinsRt = ui.coinsText.rectTransform;
            coinsRt.anchorMin = new Vector2(0f, 1f);
            coinsRt.anchorMax = new Vector2(0f, 1f);
            coinsRt.pivot = new Vector2(0f, 0.5f);
            coinsRt.anchoredPosition = new Vector2(150, -48);

            ui.levelText = MakeText(ui.hudPanel.transform, "LevelText", levelDisplay, 34,
                new Color(1, 1, 1, 0.85f), new Vector2(0, -44), new Vector2(500, 52));
            var levelRt = ui.levelText.rectTransform;
            levelRt.anchorMin = new Vector2(0.5f, 1f);
            levelRt.anchorMax = new Vector2(0.5f, 1f);
            levelRt.pivot = new Vector2(0.5f, 0.5f);
            levelRt.anchoredPosition = new Vector2(0, -44);

            ui.heartFullSprite = AssetFinder.SpriteByName("hud_heart");
            ui.heartEmptySprite = AssetFinder.SpriteByName("hud_heart_empty");
            ui.heartImages = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var heart = MakeImage(ui.hudPanel.transform, "Heart" + i,
                    ui.heartFullSprite, Color.white,
                    new Vector2(-120 - i * 62, -48), new Vector2(50, 50), new Vector2(1f, 1f));
                ui.heartImages[i] = heart;
            }

            var pauseBtn = MakeButton(ui.hudPanel.transform, "PauseButton", "II",
                new Vector2(-48, -48), new Vector2(56, 56), "button_round_depth_flat");
            var pauseRt = pauseBtn.GetComponent<RectTransform>();
            pauseRt.anchorMin = new Vector2(1f, 1f);
            pauseRt.anchorMax = new Vector2(1f, 1f);
            pauseRt.pivot = new Vector2(0.5f, 0.5f);
            pauseRt.anchoredPosition = new Vector2(-48, -48);
            ui.pauseButton = pauseBtn;

            ui.messageText = MakeText(canvas.transform, "MessageText", "", 36,
                new Color(1f, 0.95f, 0.5f), new Vector2(0, 130), new Vector2(1100, 60));
            var msgRt = ui.messageText.rectTransform;
            msgRt.anchorMin = new Vector2(0.5f, 0f);
            msgRt.anchorMax = new Vector2(0.5f, 0f);
            msgRt.pivot = new Vector2(0.5f, 0.5f);
            msgRt.anchoredPosition = new Vector2(0, 130);

            // --- Pause panel ---
            var pausePanel = MakeOverlayPanel(canvas.transform, "PausePanel", "PAUSED");
            ui.pausePanel = pausePanel;
            ui.resumeButton = MakeButton(pausePanel.transform, "ResumeButton", "Resume", new Vector2(0, 60), new Vector2(340, 72));
            ui.restartFromPauseButton = MakeButton(pausePanel.transform, "RestartButton", "Restart Level", new Vector2(0, -35), new Vector2(340, 72));
            ui.menuFromPauseButton = MakeButton(pausePanel.transform, "MenuButton", "Main Menu", new Vector2(0, -130), new Vector2(340, 72));

            // --- Win panel ---
            var winPanel = MakeOverlayPanel(canvas.transform, "WinPanel", "LEVEL COMPLETE!");
            AddPanelSubtitle(winPanel, "Great job, adventurer!");
            ui.winPanel = winPanel;
            if (isFinalLevel)
                ui.nextLevelButton = MakeButton(winPanel.transform, "PlayAgainButton", "Play Again", new Vector2(0, 60), new Vector2(340, 72));
            ui.winRestartButton = MakeButton(winPanel.transform, "ReplayButton", "Replay Level", new Vector2(0, -35), new Vector2(340, 72));
            ui.winMenuButton = MakeButton(winPanel.transform, "MenuButton", "Main Menu", new Vector2(0, -130), new Vector2(340, 72));

            // --- Lose panel ---
            var losePanel = MakeOverlayPanel(canvas.transform, "LosePanel", "GAME OVER");
            AddPanelSubtitle(losePanel, "Don't give up - try again!");
            ui.losePanel = losePanel;
            ui.loseRestartButton = MakeButton(losePanel.transform, "RetryButton", "Try Again", new Vector2(0, 60), new Vector2(340, 72), "button_rectangle_depth_flat");
            ui.loseMenuButton = MakeButton(losePanel.transform, "MenuButton", "Main Menu", new Vector2(0, -35), new Vector2(340, 72));
        }

        private static void AddPanelSubtitle(GameObject panel, string text)
        {
            MakeText(panel.transform, "Subtitle", text, 30, new Color(1, 1, 1, 0.85f),
                new Vector2(0, 115), new Vector2(700, 50));
        }

        // ------------------------------------------------------------------
        // World helpers
        // ------------------------------------------------------------------
        private static Tilemap CreateGroundTilemap(out GameObject gridRoot)
        {
            gridRoot = new GameObject("Grid");
            var grid = gridRoot.AddComponent<Grid>();
            grid.cellSize = Vector3.one;

            var groundGo = new GameObject("Ground");
            groundGo.transform.SetParent(gridRoot.transform);
            groundGo.layer = AssetFinder.GroundLayerIndex;
            groundGo.tag = "Ground";
            var tilemap = groundGo.AddComponent<Tilemap>();
            var renderer = groundGo.AddComponent<TilemapRenderer>();
            PrefabFactory.SetSorting(renderer, PrefabFactory.SortGround, 0);
            groundGo.AddComponent<TilemapCollider2D>();
            return tilemap;
        }

        private static void GroundSegment(Tilemap tilemap, string topTile, string underTile, string deepTile,
            int x1, int x2, int topY, int depth = 3)
        {
            for (int x = x1; x <= x2; x++)
            {
                tilemap.SetTile(new Vector3Int(x, topY, 0), PrefabFactory.Tiles[topTile]);
                if (depth >= 1)
                    tilemap.SetTile(new Vector3Int(x, topY - 1, 0), PrefabFactory.Tiles[underTile]);
                for (int d = 2; d <= depth; d++)
                    tilemap.SetTile(new Vector3Int(x, topY - d, 0), PrefabFactory.Tiles[deepTile]);
            }
        }

        private static void PlatformRow(Tilemap tilemap, string tileName, int x1, int x2, int y)
        {
            for (int x = x1; x <= x2; x++)
                tilemap.SetTile(new Vector3Int(x, y, 0), PrefabFactory.Tiles[tileName]);
        }

        private static GameObject Place(GameObject prefab, float x, float y, Transform parent, string instanceName = null)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.position = new Vector3(x, y, 0f);
            if (!string.IsNullOrEmpty(instanceName)) instance.name = instanceName;
            return instance;
        }

        private static GameObject Group(string name, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent);
            return go;
        }

        private static void Deco(Transform parent, string spriteName, float x, float y, float scale = 1f)
        {
            var sprite = AssetFinder.SpriteByName(spriteName);
            if (sprite == null) return;
            var go = new GameObject(spriteName);
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            PrefabFactory.SetSorting(sr, PrefabFactory.SortBackground, -2);
        }

        private static void CoinRow(GameObject prefab, Transform parent, int x1, int x2, float y)
        {
            for (int x = x1; x <= x2; x++)
                Place(prefab, x + 0.5f, y, parent);
        }

        private static Light2D AddLight(Transform parent, Vector3 localPos, Light2D.LightType type,
            Color color, float intensity, float inner = 1f, float outer = 4f, string name = "Light2D")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light2D>();
            light.lightType = type;
            light.color = color;
            light.intensity = intensity;
            if (type == Light2D.LightType.Point)
            {
                light.pointLightInnerRadius = inner;
                light.pointLightOuterRadius = outer;
            }
            return light;
        }

        private static Camera CreateCamera(Color background, float camY, float minX, float maxX, Transform target)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            cam.nearClipPlane = -100f;
            go.AddComponent<AudioListener>();

            var follow = go.AddComponent<CameraFollow>();
            follow.target = target;
            follow.minX = minX;
            follow.maxX = maxX;
            follow.lockedY = camY;
            follow.offset = new Vector3(0f, 1.2f, -10f);
            go.transform.position = new Vector3(target.position.x, camY, -10f);
            return cam;
        }

        private static void BuildBackground(Transform parent, string backgroundSprite, Color tint,
            float centerX, float camY,
            (string sprite, float x, float y, float scale)[] decor)
        {
            var root = Group("Background", parent);
            var sky = Group("SkyLayer", root.transform);
            var skySprite = AssetFinder.SpriteByName(backgroundSprite);
            if (skySprite != null)
            {
                var go = new GameObject("Sky");
                go.transform.SetParent(sky.transform);
                go.transform.position = new Vector3(centerX, camY + 0.4f, 0f);
                go.transform.localScale = new Vector3(24f, 5.6f, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = skySprite;
                sr.color = tint;
                PrefabFactory.SetSorting(sr, PrefabFactory.SortBackground, -10);
            }

            var far = Group("FarDecor", root.transform);
            foreach (var d in decor)
                Deco(far.transform, d.sprite, d.x, d.y, d.scale);

            var parallax = root.AddComponent<ParallaxBackground>();
            parallax.layers = new[] { sky.transform, far.transform };
            parallax.factors = new[] { 0.92f, 0.7f };
        }

        private static void SaveScene(string sceneName)
        {
            string path = $"Assets/_Scenes/{sceneName}.unity";
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), path);
            Debug.Log($"[CrystalQuest] Saved scene {path}");
        }

        // ------------------------------------------------------------------
        // MainMenu
        // ------------------------------------------------------------------
        public static void BuildMainMenu()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();
            CreateAudioManager();

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.3f, 0.6f, 0.95f);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0, 0, -10);

            AddLight(null, new Vector3(0, 2, 0), Light2D.LightType.Global, Color.white, 1f, name: "GlobalLight");

            var canvas = CreateCanvas();
            var bgImg = Stretch(canvas.transform, "MenuBackground").gameObject.AddComponent<Image>();
            bgImg.sprite = AssetFinder.SpriteByName("background_color_hills");
            bgImg.color = Color.white;

            MakeText(canvas.transform, "Title", "CRYSTAL QUEST", 96, Color.white,
                new Vector2(0, 330), new Vector2(1200, 130));
            MakeText(canvas.transform, "Subtitle", "Collect the gems - stomp the slimes - reach the flag!", 32,
                new Color(1, 1, 1, 0.9f), new Vector2(0, 255), new Vector2(1100, 50));

            // Mascot: uses the sprite sliced from the characters spritesheet.
            var mascotSprite = AssetFinder.SpriteByName("character_pink_jump");
            MakeImage(canvas.transform, "Mascot", mascotSprite, Color.white,
                new Vector2(430, 230), new Vector2(190, 190));

            var menu = new GameObject("MainMenuUI");
            var menuUi = menu.AddComponent<MainMenuUI>();
            menuUi.startButton = MakeButton(canvas.transform, "StartButton", "START", new Vector2(0, 110), new Vector2(380, 84));
            menuUi.howToButton = MakeButton(canvas.transform, "HowToButton", "HOW TO PLAY", new Vector2(0, 5), new Vector2(380, 84));
            menuUi.quitButton = MakeButton(canvas.transform, "QuitButton", "QUIT", new Vector2(0, -100), new Vector2(380, 84));

            var howTo = MakeOverlayPanel(canvas.transform, "HowToPanel", "HOW TO PLAY");
            menuUi.howToPanel = howTo;
            var instructions = MakeText(howTo.transform, "Instructions",
                "Move:  A / D or Left - Right arrows\nJump:  Space (or W / Up)\n" +
                "Stomp slimes and bees to defeat them.\nTouch spikes, saws and enemy fire to lose a heart.\n" +
                "Collect enough coins, then reach the flag!\nPause anytime with ESC.",
                29, Color.white, new Vector2(0, 35), new Vector2(800, 250), wrap: true);
            instructions.alignment = TextAlignmentOptions.Center;
            menuUi.closeHowToButton = MakeButton(howTo.transform, "CloseButton", "CLOSE", new Vector2(0, -150), new Vector2(300, 68));

            MakeText(canvas.transform, "Footer", "Crystal Quest - 2D Platformer | Unity 2022.3", 22,
                new Color(1, 1, 1, 0.65f), new Vector2(0, -500), new Vector2(900, 40));

            SaveScene("MainMenu");
        }

        // ------------------------------------------------------------------
        // Level 1 - Green Hills (day)
        // ------------------------------------------------------------------
        public static void BuildLevel1()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();

            var music = AssetFinder.LoadClip(AssetFinder.MusicFolder, "bgm_level1.wav");
            var managers = CreateManagers(music, "Level 2", 8, "Level 1 - Green Hills");
            BuildGameplayUI(managers, "Level 1 - Green Hills", false);

            AddLight(null, Vector3.zero, Light2D.LightType.Global, new Color(1f, 0.98f, 0.9f), 1f, name: "GlobalLight_Day");

            var tilemap = CreateGroundTilemap(out _);
            GroundSegment(tilemap, "terrain_grass_block_top", "terrain_dirt_block_center", "terrain_grass_block_center", 0, 9, 2);
            GroundSegment(tilemap, "terrain_grass_block_top", "terrain_dirt_block_center", "terrain_grass_block_center", 13, 22, 2);
            GroundSegment(tilemap, "terrain_grass_block_top", "terrain_dirt_block_center", "terrain_grass_block_center", 26, 34, 2);
            GroundSegment(tilemap, "terrain_grass_block_top", "terrain_dirt_block_center", "terrain_grass_block_center", 47, 56, 2);
            PlatformRow(tilemap, "block_plank", 15, 17, 4);
            PlatformRow(tilemap, "block_plank", 19, 21, 6);
            PlatformRow(tilemap, "block_plank", 23, 25, 4);
            PlatformRow(tilemap, "block_plank", 36, 40, 6);

            BuildBackground(null, "background_color_hills", Color.white, 28f, 3.4f,
                new (string, float, float, float)[]
                {
                    ("hill_top", 8.5f, 3.4f, 1.4f), ("bush", 20.5f, 3.3f, 1.2f),
                    ("hill_top", 37.5f, 3.4f, 1.4f), ("bush", 52.5f, 3.3f, 1.2f),
                });

            var pickups = Group("Pickups");
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 5, 7, 3.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 16, 18, 3.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 15, 17, 5.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 23, 25, 5.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 28, 29, 4.4f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 51, 52, 3.6f);
            Place(PrefabFactory.GemRedPrefab, 38.5f, 7.8f, pickups.transform);
            Place(PrefabFactory.HeartPrefab, 54.5f, 3.6f, pickups.transform);

            var props = Group("Props");
            Place(PrefabFactory.SpikesPrefab, 28.5f, 3f, props.transform);
            Place(PrefabFactory.SpikesPrefab, 29.5f, 3f, props.transform);
            Place(PrefabFactory.SpringPrefab, 34.5f, 3.4f, props.transform);
            var moving = Place(PrefabFactory.MovingPlatformPrefab, 43f, 6f, props.transform);
            moving.GetComponent<MovingPlatform>().travel = new Vector3(4f, 0f, 0f);
            Place(PrefabFactory.GoalPrefab, 55.5f, 3f, props.transform);

            var deco = Group("Decorations");
            Deco(deco.transform, "sign", 3.5f, 3.35f);
            Deco(deco.transform, "fence", 8.5f, 3.3f, 1.3f);
            Deco(deco.transform, "bush", 21.5f, 3.3f);
            Deco(deco.transform, "rock", 12.5f, 3.2f, 0.8f);
            Deco(deco.transform, "grass", 6.5f, 3.25f);
            Deco(deco.transform, "grass", 30.5f, 3.25f);
            Deco(deco.transform, "mushroom_brown", 48.5f, 3.3f);

            var enemies = Group("Enemies");
            // Slime #1 is produced at runtime by the PrefabSpawner.
            var spawner = Group("SlimeSpawner", enemies.transform);
            spawner.transform.position = new Vector3(18f, 3.5f, 0f);
            var point = new GameObject("SpawnPoint");
            point.transform.SetParent(spawner.transform);
            point.transform.localPosition = Vector3.zero;
            var spawnerScript = spawner.AddComponent<PrefabSpawner>();
            spawnerScript.prefab = PrefabFactory.SlimeNormalPrefab;
            spawnerScript.interval = 0f;

            var snail = Place(PrefabFactory.SnailPrefab, 31.5f, 3.5f, enemies.transform);
            snail.GetComponent<EnemyPatrol>().patrolRange = 2f;
            var bee = Place(PrefabFactory.BeePrefab, 24.5f, 6.4f, enemies.transform);
            bee.GetComponent<FlyingEnemy>().patrolRange = 1.2f;
            Place(PrefabFactory.SlimeNormalPrefab, 50.5f, 3.5f, enemies.transform);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(PrefabFactory.PlayerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(2f, 3.6f, 0f);

            CreateCamera(new Color(0.45f, 0.75f, 1f), 3.4f, 8f, 48f, player.transform);

            SaveScene("Level 1");
        }

        // ------------------------------------------------------------------
        // Level 2 - Night Mushroom Cave (purple, 2D lights, more hazards)
        // ------------------------------------------------------------------
        public static void BuildLevel2()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();

            var music = AssetFinder.LoadClip(AssetFinder.MusicFolder, "bgm_level2.wav");
            var managers = CreateManagers(music, "", 10, "Level 2 - Night Cave");
            BuildGameplayUI(managers, "Level 2 - Night Cave", true);

            // Dim blue global light + warm torch point lights = night mood.
            AddLight(null, Vector3.zero, Light2D.LightType.Global, new Color(0.5f, 0.55f, 0.9f), 0.38f, name: "GlobalLight_Night");

            var tilemap = CreateGroundTilemap(out _);
            GroundSegment(tilemap, "terrain_purple_block_top", "terrain_purple_block_center", "terrain_purple_block_center", 0, 8, 2);
            GroundSegment(tilemap, "terrain_purple_block_top", "terrain_purple_block_center", "terrain_purple_block_center", 12, 20, 2);
            GroundSegment(tilemap, "terrain_purple_block_top", "terrain_purple_block_center", "terrain_purple_block_center", 30, 35, 4);
            GroundSegment(tilemap, "terrain_purple_block_top", "terrain_purple_block_center", "terrain_purple_block_center", 42, 56, 3);
            PlatformRow(tilemap, "bridge_logs", 22, 24, 5);
            PlatformRow(tilemap, "bridge_logs", 26, 28, 6);

            BuildBackground(null, "background_color_mushrooms", new Color(0.45f, 0.42f, 0.68f), 28f, 4f,
                new (string, float, float, float)[]
                {
                    ("mushroom_red", 10.5f, 2.6f, 1.6f), ("hill_top", 24.5f, 3.8f, 1.4f),
                    ("mushroom_brown", 39.5f, 3.2f, 1.6f), ("hill_top", 50.5f, 4.2f, 1.4f),
                });

            var pickups = Group("Pickups");
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 3, 5, 3.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 14, 15, 4.4f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 22, 24, 6.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 26, 28, 7.6f);
            CoinRow(PrefabFactory.CoinPrefab, pickups.transform, 51, 53, 4.6f);
            Place(PrefabFactory.CoinPrefab, 10.5f, 6.2f, pickups.transform);
            Place(PrefabFactory.CoinPrefab, 45.5f, 6f, pickups.transform);
            Place(PrefabFactory.GemBluePrefab, 27.5f, 8.4f, pickups.transform);
            Place(PrefabFactory.HeartPrefab, 54.5f, 4.6f, pickups.transform);

            var props = Group("Props");
            Place(PrefabFactory.SpikesPrefab, 14.5f, 3f, props.transform);
            Place(PrefabFactory.SpikesPrefab, 15.5f, 3f, props.transform);
            Place(PrefabFactory.SpringPrefab, 20.5f, 3.4f, props.transform);

            var vertical = Place(PrefabFactory.MovingPlatformPrefab, 10.5f, 3f, props.transform);
            var verticalScript = vertical.GetComponent<MovingPlatform>();
            verticalScript.travel = new Vector3(0f, 2.5f, 0f);
            verticalScript.speed = 0.7f;

            var horizontal = Place(PrefabFactory.MovingPlatformPrefab, 38.5f, 4.2f, props.transform);
            var horizontalScript = horizontal.GetComponent<MovingPlatform>();
            horizontalScript.travel = new Vector3(3.5f, 0f, 0f);
            horizontalScript.speed = 0.9f;

            Place(PrefabFactory.SawPrefab, 45.5f, 4.45f, props.transform);
            Place(PrefabFactory.GoalPrefab, 55.5f, 4f, props.transform);

            var deco = Group("Decorations");
            Deco(deco.transform, "mushroom_red", 5.5f, 3.4f, 1.1f);
            Deco(deco.transform, "mushroom_brown", 13.5f, 3.3f);
            Deco(deco.transform, "rock", 24.5f, 3.2f, 0.9f);
            Deco(deco.transform, "grass_purple", 18.5f, 3.25f);
            Deco(deco.transform, "mushroom_red", 33.5f, 5.4f, 1.1f);
            Deco(deco.transform, "fence", 43.5f, 4.3f, 1.2f);

            // Torches: red mushrooms + warm point lights + firefly particles.
            (float x, float y)[] torchPositions =
            {
                (5.5f, 4.6f), (15.5f, 4.6f), (27.5f, 8.4f), (38.5f, 6.2f), (48.5f, 5.8f),
            };
            foreach (var tp in torchPositions)
            {
                AddLight(null, new Vector3(tp.x, tp.y, 0f), Light2D.LightType.Point,
                    new Color(1f, 0.62f, 0.28f), 1.15f, 1f, 4.5f, "TorchLight");
                Deco(deco.transform, "mushroom_red", tp.x, tp.y - 1.3f, 0.8f);
            }
            foreach (var fp in new[] { new Vector2(16f, 5f), new Vector2(38f, 6f), new Vector2(48f, 6f) })
            {
                var fireflies = (GameObject)PrefabUtility.InstantiatePrefab(PrefabFactory.FirefliesPrefab, deco.transform);
                fireflies.transform.position = new Vector3(fp.x, fp.y, 0f);
            }

            var enemies = Group("Enemies");
            Place(PrefabFactory.BarnaclePrefab, 18.5f, 3.5f, enemies.transform);
            Place(PrefabFactory.BarnaclePrefab, 49.5f, 4.5f, enemies.transform);
            var fireSlime = Place(PrefabFactory.SlimeFirePrefab, 17.5f, 3.5f, enemies.transform);
            fireSlime.GetComponent<EnemyPatrol>().patrolRange = 1.8f;
            Place(PrefabFactory.BeePrefab, 38.5f, 6.8f, enemies.transform);

            // Periodic spawner keeps pressure on the two later segments.
            var spawner = Group("FireSlimeSpawner", enemies.transform);
            var spawnerScript = spawner.AddComponent<PrefabSpawner>();
            spawnerScript.prefab = PrefabFactory.SlimeFirePrefab;
            spawnerScript.interval = 9f;
            spawnerScript.maxAlive = 3;
            foreach (var sp in new[] { new Vector2(32.5f, 5.5f), new Vector2(47.5f, 4.5f) })
            {
                var point = new GameObject("SpawnPoint");
                point.transform.SetParent(spawner.transform);
                point.transform.localPosition = new Vector3(sp.x, sp.y, 0f);
            }

            var player = (GameObject)PrefabUtility.InstantiatePrefab(PrefabFactory.PlayerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(2f, 3.6f, 0f);
            // Soft personal light so the cave stays readable around the player.
            AddLight(player.transform, new Vector3(0f, 0.3f, -1f), Light2D.LightType.Point,
                new Color(1f, 0.95f, 0.85f), 0.55f, 0.8f, 3.2f, "PlayerLight");

            CreateCamera(new Color(0.08f, 0.09f, 0.2f), 4f, 8f, 50f, player.transform);

            SaveScene("Level 2");
        }
    }
}
