using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.Tilemaps;

namespace CrystalQuest.Editor
{
    /// <summary>
    /// Builds every reusable asset of the game:
    /// Tile assets, particle prefabs, Animator controllers/clips and
    /// entity prefabs (player, enemies, pickups, projectiles, props).
    /// Sorting-layer IDs are written directly (1001..1004) to match the
    /// IDs registered in TagManager by AssetFinder.SetupTagsAndLayers().
    /// </summary>
    public static class PrefabFactory
    {
        public static TMP_FontAsset UiFont { get; private set; }
        public static readonly Dictionary<string, Tile> Tiles = new Dictionary<string, Tile>();

        public static GameObject PlayerPrefab { get; private set; }
        public static GameObject SlimeNormalPrefab { get; private set; }
        public static GameObject SlimeFirePrefab { get; private set; }
        public static GameObject SnailPrefab { get; private set; }
        public static GameObject BeePrefab { get; private set; }
        public static GameObject BarnaclePrefab { get; private set; }
        public static GameObject SawPrefab { get; private set; }
        public static GameObject CoinPrefab { get; private set; }
        public static GameObject GemRedPrefab { get; private set; }
        public static GameObject GemBluePrefab { get; private set; }
        public static GameObject HeartPrefab { get; private set; }
        public static GameObject SpringPrefab { get; private set; }
        public static GameObject MovingPlatformPrefab { get; private set; }
        public static GameObject GoalPrefab { get; private set; }
        public static GameObject SpikesPrefab { get; private set; }
        public static GameObject ProjectilePrefab { get; private set; }
        public static GameObject CoinBurstPrefab { get; private set; }
        public static GameObject GemBurstPrefab { get; private set; }
        public static GameObject HealBurstPrefab { get; private set; }
        public static GameObject DeathBurstPrefab { get; private set; }
        public static GameObject ImpactBurstPrefab { get; private set; }
        public static GameObject CelebrationPrefab { get; private set; }
        public static GameObject FirefliesPrefab { get; private set; }

        // Sorting layer IDs (must match AssetFinder.EnsureSortingLayer ids)
        public const int SortBackground = 1001;
        public const int SortGround = 1002;
        public const int SortEntities = 1003;
        public const int SortEffects = 1004;

        private static readonly string[] NeededTiles =
        {
            "terrain_grass_block_top", "terrain_grass_block_center", "terrain_dirt_block_center",
            "terrain_purple_block_top", "terrain_purple_block_center",
            "block_plank", "bridge_logs",
        };

        public static void EnsureFolder(string path)
        {
            string[] parts = path.Replace('\\', '/').Split('/');
            string current = "";
            foreach (string part in parts)
            {
                string next = string.IsNullOrEmpty(current) ? part : current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }

        public static void SetSorting(Renderer renderer, int layerId, int order)
        {
            renderer.sortingLayerID = layerId;
            renderer.sortingOrder = order;
        }

        private static GameObject SavePrefab(GameObject root, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path));
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                AssetDatabase.DeleteAsset(path);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static SpriteRenderer AddSprite(GameObject parent, string spriteName,
            int sortingId, int order, Vector3 localPos, Vector3 localScale)
        {
            var go = new GameObject("Body");
            go.transform.SetParent(parent.transform);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetFinder.SpriteByName(spriteName);
            SetSorting(sr, sortingId, order);
            return sr;
        }

        // ------------------------------------------------------------------
        // Font (TextMeshPro asset from the imported Kenney Pixel TTF)
        // ------------------------------------------------------------------
        public static void CreateFontAsset()
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>($"{AssetFinder.FontsFolder}/Kenney Pixel.ttf");
            if (font == null)
            {
                Debug.LogWarning("[CrystalQuest] Kenney Pixel font not found, using TMP default.");
                return;
            }
            string path = $"{AssetFinder.FontsFolder}/KenneyPixelTMP.asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing != null
                && existing.atlasTextures != null
                && existing.atlasTextures.Length > 0
                && existing.atlasTextures[0] != null
                && existing.atlasTextures[0].width > 0)
            {
                UiFont = existing;
                return;
            }
            if (existing != null)
                AssetDatabase.DeleteAsset(path); // empty atlas from an older run

            // TMP shaders/settings are required to bake the atlas material.
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length == 0)
            {
                AssetDatabase.ImportPackage(
                    "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage",
                    false);
                AssetDatabase.Refresh();
            }

            try
            {
                // Dynamic mode keeps a reference to the source TTF so that
                // TryAddCharacters below can load the font face and bake glyphs.
                UiFont = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA,
                    1024, 1024, AtlasPopulationMode.Dynamic);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[CrystalQuest] TMP font creation failed ({ex.Message}), using TMP default font.");
                UiFont = null;
                return;
            }
            if (UiFont == null)
            {
                Debug.LogWarning("[CrystalQuest] TMP font creation returned null, using TMP default.");
                return;
            }
            UiFont.name = "KenneyPixelTMP";

            // CreateFontAsset only allocates an empty atlas: bake the
            // printable ASCII glyphs into it (same as the Font Asset Creator).
            var printable = new System.Text.StringBuilder();
            for (int i = 32; i <= 126; i++) printable.Append((char)i);
            UiFont.TryAddCharacters(printable.ToString());

            AssetDatabase.CreateAsset(UiFont, path);
            if (UiFont.atlasTextures != null && UiFont.atlasTextures.Length > 0 && UiFont.atlasTextures[0] != null)
                AssetDatabase.AddObjectToAsset(UiFont.atlasTextures[0], UiFont);
            if (UiFont.material != null)
                AssetDatabase.AddObjectToAsset(UiFont.material, UiFont);
            EditorUtility.SetDirty(UiFont);
            AssetDatabase.SaveAssets();
            Debug.Log("[CrystalQuest] Created TMP font asset from Kenney Pixel.ttf");
        }

        // ------------------------------------------------------------------
        // Tiles
        // ------------------------------------------------------------------
        public static void CreateTileAssets()
        {
            string folder = $"{AssetFinder.TilesFolder}/TileAssets";
            EnsureFolder(folder);
            Tiles.Clear();
            foreach (string name in NeededTiles)
            {
                var sprite = AssetFinder.SpriteByName(name);
                if (sprite == null)
                {
                    Debug.LogWarning($"[CrystalQuest] Tile sprite missing: {name}");
                    continue;
                }
                string path = $"{folder}/{name}.asset";
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tile == null)
                {
                    tile = ScriptableObject.CreateInstance<Tile>();
                    tile.sprite = sprite;
                    tile.color = Color.white;
                    tile.colliderType = Tile.ColliderType.Grid;
                    AssetDatabase.CreateAsset(tile, path);
                }
                Tiles[name] = tile;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[CrystalQuest] Tile assets ready: {Tiles.Count}");
        }

        // ------------------------------------------------------------------
        // Animation clips + controllers
        // ------------------------------------------------------------------
        private static AnimationClip CreateClip(string subFolder, string clipName, Sprite[] frames, float fps, bool loop)
        {
            if (frames == null || frames.Length == 0) return null;
            string folder = $"{AssetFinder.AnimationsFolder}/{subFolder}";
            EnsureFolder(folder);
            string path = $"{folder}/{clipName}.anim";
            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(path) != null)
                AssetDatabase.DeleteAsset(path);

            var clip = new AnimationClip { frameRate = fps, wrapMode = loop ? WrapMode.Loop : WrapMode.ClampForever };
            var binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite",
            };
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
                keyframes[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimatorController CreateController(string subFolder, string name)
        {
            string folder = $"{AssetFinder.AnimationsFolder}/{subFolder}";
            EnsureFolder(folder);
            string path = $"{folder}/{name}.controller";
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null)
                AssetDatabase.DeleteAsset(path);
            return AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        private static AnimatorStateTransition AddTransition(AnimatorState from, AnimatorState to, float duration = 0.05f)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = false;
            t.hasFixedDuration = false;
            t.duration = duration;
            t.canTransitionToSelf = false;
            return t;
        }

        private static AnimatorStateTransition AddAnyTransition(AnimatorStateMachine sm, AnimatorState to)
        {
            var t = sm.AddAnyStateTransition(to);
            t.hasExitTime = false;
            t.hasFixedDuration = false;
            t.duration = 0.05f;
            t.canTransitionToSelf = false;
            return t;
        }

        private static RuntimeAnimatorController CreatePlayerController()
        {
            string[] colors = { "character_pink", "character_beige" };
            string p = null;
            foreach (string c in colors)
                if (AssetFinder.SpriteByName(c + "_idle") != null) { p = c; break; }
            if (p == null) return null;

            var idle = CreateClip("Player", p + "_idle", AssetFinder.SpritesByName(p + "_idle"), 8, false);
            var run = CreateClip("Player", p + "_run", AssetFinder.SpritesByName(p + "_walk_a", p + "_walk_b"), 8, true);
            var jump = CreateClip("Player", p + "_jump", AssetFinder.SpritesByName(p + "_jump"), 8, false);
            var fall = CreateClip("Player", p + "_fall", AssetFinder.SpritesByName(p + "_jump"), 8, false);
            var hurt = CreateClip("Player", p + "_hurt", AssetFinder.SpritesByName(p + "_hit"), 8, false);

            var controller = CreateController("Player", "PlayerController");
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("VerticalVelocity", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);

            var sm = controller.layers[0].stateMachine;
            var idleState = sm.AddState("Idle"); idleState.motion = idle;
            var runState = sm.AddState("Run"); runState.motion = run;
            var jumpState = sm.AddState("Jump"); jumpState.motion = jump;
            var fallState = sm.AddState("Fall"); fallState.motion = fall;
            var hurtState = sm.AddState("Hurt"); hurtState.motion = hurt;
            sm.defaultState = idleState;

            void ToRun(AnimatorState from) { var t = AddTransition(from, runState); t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed"); t.AddCondition(AnimatorConditionMode.If, 0, "Grounded"); }
            void ToIdle(AnimatorState from) { var t = AddTransition(from, idleState); t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed"); t.AddCondition(AnimatorConditionMode.If, 0, "Grounded"); }
            void ToJump(AnimatorStateMachine machine) { var t = AddAnyTransition(machine, jumpState); t.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded"); t.AddCondition(AnimatorConditionMode.Greater, 0.5f, "VerticalVelocity"); }
            void ToFall(AnimatorStateMachine machine) { var t = AddAnyTransition(machine, fallState); t.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded"); t.AddCondition(AnimatorConditionMode.Less, 0.5f, "VerticalVelocity"); }
            void ToHurt(AnimatorState from) { var t = AddTransition(from, hurtState, 0f); t.AddCondition(AnimatorConditionMode.If, 0, "Hurt"); }

            ToRun(idleState); ToIdle(runState);
            ToJump(sm); ToFall(sm);
            ToIdle(jumpState); ToRun(jumpState); ToIdle(fallState); ToRun(fallState);
            ToHurt(idleState); ToHurt(runState); ToHurt(jumpState); ToHurt(fallState);
            var exitHurt = AddTransition(hurtState, idleState, 0f);
            exitHurt.hasExitTime = true; exitHurt.exitTime = 0.9f;
            return controller;
        }

        private static RuntimeAnimatorController CreateWalkController(string subFolder, string controllerName,
            string walkA, string walkB, string deadSprite, string walkClipSuffix = "walk")
        {
            var walk = CreateClip(subFolder, controllerName + "_" + walkClipSuffix,
                AssetFinder.SpritesByName(walkA, walkB), 6, true);
            var dead = CreateClip(subFolder, controllerName + "_dead",
                AssetFinder.SpritesByName(deadSprite), 6, false);
            var controller = CreateController(subFolder, controllerName);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);
            var sm = controller.layers[0].stateMachine;
            var walkState = sm.AddState("Walk"); walkState.motion = walk;
            var deadState = sm.AddState("Dead"); deadState.motion = dead;
            sm.defaultState = walkState;
            var t = AddTransition(walkState, deadState);
            t.AddCondition(AnimatorConditionMode.If, 0, "Dead");
            return controller;
        }

        private static RuntimeAnimatorController CreateShooterController()
        {
            var rest = CreateClip("Enemies", "barnacle_rest", AssetFinder.SpritesByName("barnacle_attack_rest"), 6, false);
            var attack = CreateClip("Enemies", "barnacle_attack",
                AssetFinder.SpritesByName("barnacle_attack_a", "barnacle_attack_b"), 8, true);
            var dead = CreateClip("Enemies", "barnacle_dead",
                AssetFinder.SpritesByName("barnacle_attack_rest"), 6, false);
            var controller = CreateController("Enemies", "BarnacleController");
            controller.AddParameter("Shoot", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);
            var sm = controller.layers[0].stateMachine;
            var restState = sm.AddState("Rest"); restState.motion = rest;
            var attackState = sm.AddState("Attack"); attackState.motion = attack;
            var deadState = sm.AddState("Dead"); deadState.motion = dead;
            sm.defaultState = restState;
            var t1 = AddTransition(restState, attackState, 0f);
            t1.AddCondition(AnimatorConditionMode.If, 0, "Shoot");
            var t2 = AddTransition(attackState, restState, 0f);
            t2.hasExitTime = true; t2.exitTime = 0.9f;
            var t3 = AddTransition(restState, deadState);
            t3.AddCondition(AnimatorConditionMode.If, 0, "Dead");
            return controller;
        }

        private static RuntimeAnimatorController CreateFlagController()
        {
            var wave = CreateClip("Environment", "flag_wave",
                AssetFinder.SpritesByName("flag_green_a", "flag_green_b"), 4, true);
            var controller = CreateController("Environment", "FlagController");
            var sm = controller.layers[0].stateMachine;
            var state = sm.AddState("Wave"); state.motion = wave;
            sm.defaultState = state;
            return controller;
        }

        // ------------------------------------------------------------------
        // Particles
        // ------------------------------------------------------------------
        private static Gradient MakeGradient(Color color)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            return gradient;
        }

        private static Material softParticleMaterial;

        /// <summary>Soft round sprite texture + material for particle renderers
        /// (without it the player build shows magenta squares).</summary>
        private static Material GetSoftDotMaterial()
        {
            if (softParticleMaterial != null) return softParticleMaterial;
            string folder = "Assets/Art/Effects";
            EnsureFolder(folder);
            string texPath = folder + "/soft_dot.png";
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex == null)
            {
                tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
                for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float dx = x - 31.5f, dy = y - 31.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 31.5f;
                    float a = Mathf.Clamp01(1f - d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
                tex.Apply();
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), texPath);
                File.WriteAllBytes(fullPath, tex.EncodeToPNG());
                AssetDatabase.ImportAsset(texPath);
                tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            }

            string matPath = folder + "/SoftParticle.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                var shader = Shader.Find("Sprites/Default");
                mat = new Material(shader) { name = "SoftParticle" };
                mat.mainTexture = tex;
                AssetDatabase.CreateAsset(mat, matPath);
            }
            softParticleMaterial = mat;
            return mat;
        }

        private static ParticleSystem ConfigureBurst(GameObject root, Color color, int count,
            float startSpeed, float size, float gravity, float lifetime)
        {
            var ps = root.GetComponent<ParticleSystem>();
            if (ps == null) ps = root.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.4f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(startSpeed * 0.4f, startSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = MakeGradient(color);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0, (short)count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.material = GetSoftDotMaterial();
                SetSorting(renderer, SortEffects, 10);
            }
            return ps;
        }

        private static GameObject CreateBurstPrefab(string name, Color color, int count,
            float speed, float size, float gravity, bool oneShot = true)
        {
            var root = new GameObject(name);
            ConfigureBurst(root, color, count, speed, size, gravity, 0.7f);
            if (oneShot) root.AddComponent<OneShotParticles>();
            return SavePrefab(root, $"Assets/Prefabs/Effects/{name}.prefab");
        }

        private static void CreateParticlePrefabs()
        {
            CoinBurstPrefab = CreateBurstPrefab("CoinBurst", new Color(1f, 0.85f, 0.25f), 14, 4f, 0.12f, 0.6f);
            GemBurstPrefab = CreateBurstPrefab("GemBurst", new Color(0.35f, 0.8f, 1f), 22, 5f, 0.14f, 0.4f);
            HealBurstPrefab = CreateBurstPrefab("HealBurst", new Color(0.45f, 1f, 0.55f), 16, 3f, 0.13f, -0.4f);
            DeathBurstPrefab = CreateBurstPrefab("DeathBurst", new Color(1f, 0.45f, 0.2f), 20, 5f, 0.16f, 0.8f);
            ImpactBurstPrefab = CreateBurstPrefab("ImpactBurst", new Color(0.85f, 0.85f, 0.9f), 10, 3f, 0.1f, 0.5f);

            // Celebration: three coloured burst systems on one object.
            var celebration = new GameObject("CelebrationBurst");
            ConfigureBurst(celebration, new Color(1f, 0.35f, 0.45f), 18, 6f, 0.15f, 0.9f, 0.9f);
            var extra1 = new GameObject("Blue"); extra1.transform.SetParent(celebration.transform);
            ConfigureBurst(extra1, new Color(0.35f, 0.65f, 1f), 18, 6f, 0.15f, 0.9f, 0.9f);
            var extra2 = new GameObject("Gold"); extra2.transform.SetParent(celebration.transform);
            ConfigureBurst(extra2, new Color(1f, 0.85f, 0.3f), 18, 6f, 0.15f, 0.9f, 0.9f);
            celebration.AddComponent<OneShotParticles>();
            CelebrationPrefab = SavePrefab(celebration, "Assets/Prefabs/Effects/CelebrationBurst.prefab");

            // Looping ambience (fireflies) - continuous emission, no OneShot script.
            var fireflies = new GameObject("Fireflies");
            var ps = fireflies.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true; main.playOnAwake = true; main.duration = 6f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
            main.startColor = MakeGradient(new Color(1f, 0.95f, 0.5f));
            main.gravityModifier = 0f;
            var emission = ps.emission; emission.rateOverTime = 5f;
            var shape = ps.shape; shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(9f, 3f, 0.5f);
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null) { renderer.renderMode = ParticleSystemRenderMode.Billboard; renderer.material = GetSoftDotMaterial(); SetSorting(renderer, SortEffects, 9); }
            FirefliesPrefab = SavePrefab(fireflies, "Assets/Prefabs/Effects/Fireflies.prefab");
        }

        // ------------------------------------------------------------------
        // Entity prefabs
        // ------------------------------------------------------------------
        private static GameObject CreatePlayerPrefab(RuntimeAnimatorController controller)
        {
            var root = new GameObject("Player");
            root.tag = "Player";
            root.layer = AssetFinder.PlayerLayerIndex;

            var rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 2.5f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var capsule = root.AddComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.65f, 0.95f);
            capsule.offset = new Vector2(0f, 0f);

            string spriteName = AssetFinder.SpriteByName("character_pink_idle") != null
                ? "character_pink_idle" : "character_beige_idle";
            var body = AddSprite(root, spriteName, SortEntities, 2, Vector3.zero, Vector3.one);
            var animator = body.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            var groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(root.transform);
            groundCheck.transform.localPosition = new Vector3(0f, -0.55f, 0f);

            var pc = root.AddComponent<PlayerController>();
            pc.groundCheck = groundCheck.transform;
            pc.groundLayer = (LayerMask)(1 << AssetFinder.GroundLayerIndex);
            pc.groundRadius = 0.25f;

            return SavePrefab(root, "Assets/Prefabs/Player/Player.prefab");
        }

        private static GameObject CreatePatrolEnemy(string prefabName, string walkA, string walkB,
            string deadSprite, float speed, float range, RuntimeAnimatorController controller)
        {
            var root = new GameObject(prefabName);
            root.tag = "Enemy";
            root.layer = AssetFinder.EnemyLayerIndex;
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            var col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.8f, 0.55f);
            col.offset = new Vector2(0f, -0.1f);

            var body = AddSprite(root, walkA, SortEntities, 2, Vector3.zero, Vector3.one);
            var animator = body.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            var patrol = root.AddComponent<EnemyPatrol>();
            patrol.patrolSpeed = speed;
            patrol.patrolRange = range;
            patrol.deathParticlesPrefab = DeathBurstPrefab;

            return SavePrefab(root, $"Assets/Prefabs/Enemies/Individuals/Chasers/{prefabName}.prefab");
        }

        private static GameObject CreateBeePrefab(RuntimeAnimatorController controller)
        {
            var root = new GameObject("Bee");
            root.tag = "Enemy";
            root.layer = AssetFinder.EnemyLayerIndex;
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;

            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            var body = AddSprite(root, "bee_a", SortEntities, 2, Vector3.zero, Vector3.one);
            var animator = body.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            var fly = root.AddComponent<FlyingEnemy>();
            fly.patrolSpeed = 2.2f;
            fly.patrolRange = 2.5f;
            fly.deathParticlesPrefab = DeathBurstPrefab;

            return SavePrefab(root, "Assets/Prefabs/Enemies/Individuals/Chasers/Bee.prefab");
        }

        private static GameObject CreateBarnaclePrefab(RuntimeAnimatorController controller)
        {
            var root = new GameObject("BarnacleShooter");
            root.tag = "Enemy";
            root.layer = AssetFinder.EnemyLayerIndex;
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;

            var col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.7f, 0.65f);

            var body = AddSprite(root, "barnacle_attack_rest", SortEntities, 2, Vector3.zero, Vector3.one);
            var animator = body.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            // Muzzle lives under Body so the sprite flip mirrors its position.
            var muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(body.transform);
            muzzle.transform.localPosition = new Vector3(-0.6f, 0.1f, 0f);

            var shooter = root.AddComponent<ShooterEnemy>();
            shooter.projectilePrefab = ProjectilePrefab;
            shooter.muzzle = muzzle.transform;
            shooter.deathParticlesPrefab = DeathBurstPrefab;

            return SavePrefab(root, "Assets/Prefabs/Enemies/Individuals/Stationary/BarnacleShooter.prefab");
        }

        private static GameObject CreateSawPrefab()
        {
            var root = new GameObject("SawSpinner");
            root.tag = "Hazard";
            root.layer = AssetFinder.InteractableLayerIndex;
            var col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            root.AddComponent<Hazard>();
            root.AddComponent<Spinner>().rotationSpeed = 220f;
            AddSprite(root, "saw_b", SortEntities, 2, Vector3.zero, Vector3.one);
            return SavePrefab(root, "Assets/Prefabs/Enemies/Individuals/Stationary/SawSpinner.prefab");
        }

        private static GameObject CreateCollectiblePrefab(string name, string spriteName,
            Collectible.Kind kind, int value, GameObject particles)
        {
            var root = new GameObject(name);
            root.tag = "Coin";
            root.layer = AssetFinder.InteractableLayerIndex;
            var col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            AddSprite(root, spriteName, SortEntities, 3, Vector3.zero, Vector3.one);
            var collectible = root.AddComponent<Collectible>();
            collectible.kind = kind;
            collectible.value = value;
            collectible.pickupParticlesPrefab = particles;
            return SavePrefab(root, $"Assets/Prefabs/Environment/{name}.prefab");
        }

        private static GameObject CreateSpringPrefab()
        {
            var root = new GameObject("Spring");
            root.layer = AssetFinder.InteractableLayerIndex;
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.85f, 0.55f);
            var body = AddSprite(root, "spring", SortEntities, 2, new Vector3(0f, -0.1f, 0f), Vector3.one);
            var spring = root.AddComponent<Spring>();
            spring.pressedSprite = AssetFinder.SpriteByName("spring_out");
            spring.springForce = 17f;
            return SavePrefab(root, "Assets/Prefabs/Environment/Spring.prefab");
        }

        private static GameObject CreateMovingPlatformPrefab()
        {
            var root = new GameObject("MovingPlatform");
            root.layer = AssetFinder.GroundLayerIndex;
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(3f, 1f);
            AddSprite(root, "block_plank", SortEntities, 1, Vector3.zero, new Vector3(3f, 1f, 1f));
            var platform = root.AddComponent<MovingPlatform>();
            platform.travel = new Vector3(4f, 0f, 0f);
            platform.speed = 0.8f;
            return SavePrefab(root, "Assets/Prefabs/Environment/MovingPlatform.prefab");
        }

        private static GameObject CreateGoalPrefab(RuntimeAnimatorController flagController)
        {
            var root = new GameObject("GoalFlag");
            root.tag = "Goal";
            root.layer = AssetFinder.InteractableLayerIndex;
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.4f, 2.4f);
            col.offset = new Vector2(0f, 1.1f);

            // Pole (stretched ladder sprite reads as a wooden pole).
            AddSprite(root, "ladder_middle", SortEntities, 1, new Vector3(0f, 1f, 0f), new Vector3(0.18f, 2.1f, 1f));
            var flag = AddSprite(root, "flag_green_a", SortEntities, 2, new Vector3(0.5f, 1.9f, 0f), Vector3.one);
            var animator = flag.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = flagController;

            var goal = root.AddComponent<GoalFlag>();
            goal.celebrationParticlesPrefab = CelebrationPrefab;
            return SavePrefab(root, "Assets/Prefabs/Environment/GoalFlag.prefab");
        }

        private static GameObject CreateSpikesPrefab()
        {
            var root = new GameObject("Spikes");
            root.tag = "Hazard";
            root.layer = AssetFinder.InteractableLayerIndex;
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.95f, 0.4f);
            col.offset = new Vector2(0f, 0.15f);
            root.AddComponent<Hazard>();
            AddSprite(root, "spikes", SortEntities, 1, new Vector3(0f, 0.12f, 0f), new Vector3(1f, 0.7f, 1f));
            return SavePrefab(root, "Assets/Prefabs/Environment/Spikes.prefab");
        }

        private static GameObject CreateProjectilePrefab()
        {
            var root = new GameObject("BarnacleBolt");
            root.tag = "Enemy";
            root.layer = AssetFinder.EnemyLayerIndex;
            var rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.3f;
            var body = AddSprite(root, "fireball", SortEntities, 3, Vector3.zero, new Vector3(0.55f, 0.55f, 1f));
            body.gameObject.AddComponent<Spinner>().rotationSpeed = 260f;
            var projectile = root.AddComponent<Projectile>();
            projectile.impactParticlesPrefab = ImpactBurstPrefab;
            return SavePrefab(root, "Assets/Prefabs/Projectiles/BarnacleBolt.prefab");
        }

        // ------------------------------------------------------------------
        public static void BuildAll()
        {
            CreateFontAsset();
            CreateTileAssets();
            CreateParticlePrefabs();

            var playerController = CreatePlayerController();
            var slimeController = CreateWalkController("Enemies", "SlimeNormalController",
                "slime_normal_walk_a", "slime_normal_walk_b", "slime_normal_flat");
            var slimeFireController = CreateWalkController("Enemies", "SlimeFireController",
                "slime_fire_walk_a", "slime_fire_walk_b", "slime_fire_flat");
            var snailController = CreateWalkController("Enemies", "SnailController",
                "snail_walk_a", "snail_walk_b", "snail_shell");
            var beeController = CreateWalkController("Enemies", "BeeController",
                "bee_a", "bee_b", "bee_rest");
            var barnacleController = CreateShooterController();
            var flagController = CreateFlagController();

            ProjectilePrefab = CreateProjectilePrefab();
            PlayerPrefab = CreatePlayerPrefab(playerController);
            SlimeNormalPrefab = CreatePatrolEnemy("SlimeNormal",
                "slime_normal_walk_a", "slime_normal_walk_b", "slime_normal_flat", 1.6f, 2.5f, slimeController);
            SlimeFirePrefab = CreatePatrolEnemy("SlimeFire",
                "slime_fire_walk_a", "slime_fire_walk_b", "slime_fire_flat", 2.1f, 2.5f, slimeFireController);
            SnailPrefab = CreatePatrolEnemy("Snail",
                "snail_walk_a", "snail_walk_b", "snail_shell", 0.9f, 2.2f, snailController);
            BeePrefab = CreateBeePrefab(beeController);
            BarnaclePrefab = CreateBarnaclePrefab(barnacleController);
            SawPrefab = CreateSawPrefab();

            CoinPrefab = CreateCollectiblePrefab("Coin", "coin_gold", Collectible.Kind.Coin, 1, CoinBurstPrefab);
            GemRedPrefab = CreateCollectiblePrefab("GemRed", "gem_red", Collectible.Kind.Gem, 3, GemBurstPrefab);
            GemBluePrefab = CreateCollectiblePrefab("GemBlue", "gem_blue", Collectible.Kind.Gem, 3, GemBurstPrefab);
            HeartPrefab = CreateCollectiblePrefab("Heart", "heart", Collectible.Kind.Heart, 1, HealBurstPrefab);

            SpringPrefab = CreateSpringPrefab();
            MovingPlatformPrefab = CreateMovingPlatformPrefab();
            GoalPrefab = CreateGoalPrefab(flagController);
            SpikesPrefab = CreateSpikesPrefab();

            AssetDatabase.SaveAssets();
            Debug.Log("[CrystalQuest] Prefabs + animators + particles built.");
        }
    }
}
