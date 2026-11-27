using System.Collections.Generic;
using System.Linq;
using TheLastHallway.CameraSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TheLastHallway.EditorTools
{
    /// <summary>
    /// Builds and validates the greybox foundation test scene (Day 1).
    /// Menu: The Last Hallway > Testing > ...
    /// Batch: Unity -batchmode -projectPath . -executeMethod TheLastHallway.EditorTools.TestSceneBuilder.BuildAndValidateBatch
    /// </summary>
    public static class TestSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Testing/TestScene_Foundation.unity";
        private const string SquareSpritePath = "Assets/_Project/Art/Sprites/Square.png";
        private const string SpriteLitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";

        // Layout (world units). Ground top surface sits at y = GroundTop.
        private const float GroundTop = -2.5f;
        private const float HallwayHalfLength = 20f;
        private const float PlayerHeight = 1.8f;
        private const float PlayerWidth = 0.7f;

        [MenuItem("The Last Hallway/Testing/Build Foundation Test Scene")]
        public static void BuildMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            Debug.Log($"[TestSceneBuilder] Built {ScenePath}");
        }

        [MenuItem("The Last Hallway/Testing/Validate Foundation Test Scene")]
        public static void ValidateMenu()
        {
            var errors = Validate();
            if (errors.Count == 0) Debug.Log("[TestSceneBuilder] Validation PASSED");
            else Debug.LogError("[TestSceneBuilder] Validation FAILED:\n- " + string.Join("\n- ", errors));
        }

        /// <summary>Batchmode entry point: builds, validates, exits with 0 on success.</summary>
        public static void BuildAndValidateBatch()
        {
            int code = 1;
            try
            {
                Build();
                var errors = Validate();
                if (errors.Count == 0)
                {
                    Debug.Log("[TestSceneBuilder] Validation PASSED");
                    code = 0;
                }
                else
                {
                    Debug.LogError("[TestSceneBuilder] Validation FAILED:\n- " + string.Join("\n- ", errors));
                }
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
            EditorApplication.Exit(code);
        }

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Sprite square = AssetDatabase.LoadAssetAtPath<Sprite>(SquareSpritePath);
            Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            Material spriteLit = AssetDatabase.LoadAssetAtPath<Material>(SpriteLitMaterialPath);
            if (square == null) throw new System.Exception($"Missing placeholder sprite at {SquareSpritePath}");
            if (circle == null) circle = square;

            int groundLayer = RequireLayer("Ground");
            int playerLayer = RequireLayer("Player");

            // --- Environment -------------------------------------------------
            var environment = new GameObject("--- ENVIRONMENT ---");

            var backWall = CreateSprite("BackWall", square, spriteLit, new Color(0.11f, 0.11f, 0.13f),
                "Background", 0, new Vector2(0f, 2f), new Vector2(HallwayHalfLength * 2f + 20f, 14f));
            backWall.transform.SetParent(environment.transform, true);

            var ground = CreateSprite("Ground", square, spriteLit, new Color(0.22f, 0.21f, 0.22f),
                "Environment", 0, new Vector2(0f, GroundTop - 0.5f), new Vector2(HallwayHalfLength * 2f, 1f));
            ground.layer = groundLayer;
            ground.AddComponent<BoxCollider2D>();
            ground.transform.SetParent(environment.transform, true);

            // End walls stop the player leaving the hallway. Default layer on purpose:
            // they must not count as "ground" for the jump check.
            foreach (float side in new[] { -1f, 1f })
            {
                var wall = CreateSprite(side < 0 ? "Wall_Left" : "Wall_Right", square, spriteLit,
                    new Color(0.16f, 0.15f, 0.17f), "Environment", 1,
                    new Vector2(side * (HallwayHalfLength + 0.5f), GroundTop + 4f), new Vector2(1f, 9f));
                wall.AddComponent<BoxCollider2D>();
                wall.transform.SetParent(environment.transform, true);
            }

            // --- Lighting ----------------------------------------------------
            var lightGo = new GameObject("Global Light 2D");
            var light = lightGo.AddComponent<Light2D>();
            var lightSo = new SerializedObject(light);
            lightSo.FindProperty("m_LightType").intValue = (int)Light2D.LightType.Global;
            lightSo.FindProperty("m_Intensity").floatValue = 0.6f;
            lightSo.FindProperty("m_Color").colorValue = new Color(0.75f, 0.8f, 0.95f);
            var targetLayers = lightSo.FindProperty("m_ApplyToSortingLayers");
            var ids = SortingLayer.layers.Select(l => l.id).ToArray();
            targetLayers.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++) targetLayers.GetArrayElementAtIndex(i).intValue = ids[i];
            lightSo.ApplyModifiedPropertiesWithoutUndo();

            // --- Player placeholder -----------------------------------------
            var player = new GameObject("Player") { tag = "Player", layer = playerLayer };
            player.transform.position = new Vector3(-6f, GroundTop + PlayerHeight * 0.5f, 0f);

            var rb = player.AddComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.gravityScale = 3f;

            var capsule = player.AddComponent<CapsuleCollider2D>();
            capsule.direction = CapsuleDirection2D.Vertical;
            capsule.size = new Vector2(PlayerWidth, PlayerHeight);

            var visuals = new GameObject("Visuals");
            visuals.transform.SetParent(player.transform, false);
            var body = CreateSprite("Body", square, spriteLit, new Color(0.78f, 0.74f, 0.66f),
                "Characters", 0, Vector2.zero, new Vector2(PlayerWidth, 1.25f));
            body.transform.SetParent(visuals.transform, false);
            body.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            var head = CreateSprite("Head", circle, spriteLit, new Color(0.85f, 0.8f, 0.72f),
                "Characters", 1, Vector2.zero, new Vector2(0.55f, 0.55f));
            head.transform.SetParent(visuals.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.62f, 0f);

            var groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(player.transform, false);
            groundCheck.transform.localPosition = new Vector3(0f, -PlayerHeight * 0.5f, 0f);

            var movement = player.AddComponent<PlayerMovement>();
            var moveSo = new SerializedObject(movement);
            moveSo.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;
            moveSo.FindProperty("groundCheckSize").vector2Value = new Vector2(PlayerWidth * 0.9f, 0.1f);
            moveSo.FindProperty("groundLayer").intValue = 1 << groundLayer;
            moveSo.FindProperty("jumpSpeed").floatValue = 12f;
            moveSo.ApplyModifiedPropertiesWithoutUndo();

            // --- Camera ------------------------------------------------------
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.02f, 0.03f, 1f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 100f;
            camGo.AddComponent<UniversalAdditionalCameraData>();
            camGo.AddComponent<AudioListener>();

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.Target = player.transform;
            var followSo = new SerializedObject(follow);
            // Keep the view inside the hallway: half view width = size * aspect (16:9).
            float halfWidth = cam.orthographicSize * (16f / 9f);
            followSo.FindProperty("minX").floatValue = -HallwayHalfLength + halfWidth;
            followSo.FindProperty("maxX").floatValue = HallwayHalfLength - halfWidth;
            followSo.ApplyModifiedPropertiesWithoutUndo();
            camGo.transform.position = new Vector3(-HallwayHalfLength + halfWidth, player.transform.position.y + 1.5f, -10f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
        }

        /// <summary>Opens the test scene and simulates physics in edit mode to confirm the player lands on the ground.</summary>
        public static List<string> Validate()
        {
            var errors = new List<string>();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var player = GameObject.FindWithTag("Player");
            var cam = Camera.main;
            if (player == null) { errors.Add("No GameObject tagged Player"); return errors; }
            if (cam == null) errors.Add("No camera tagged MainCamera");
            else
            {
                if (!cam.orthographic) errors.Add("Main Camera is not orthographic");
                if (cam.GetComponent<CameraFollow2D>()?.Target != player.transform) errors.Add("CameraFollow2D does not target the Player");
            }
            if (player.GetComponent<PlayerMovement>() == null) errors.Add("Player has no PlayerMovement");
            if (Object.FindAnyObjectByType<Light2D>() == null) errors.Add("No Light2D in scene");

            // Drop test: step physics ~3 seconds and check the player rests on the ground.
            var previousMode = Physics2D.simulationMode;
            float startY = player.transform.position.y;
            player.transform.position += Vector3.up * 2f; // start in the air
            Physics2D.SyncTransforms();
            try
            {
                Physics2D.simulationMode = SimulationMode2D.Script;
                for (int i = 0; i < 150; i++) Physics2D.Simulate(0.02f);
                float y = player.GetComponent<Rigidbody2D>().position.y;
                if (Mathf.Abs(y - startY) > 0.1f)
                    errors.Add($"Player did not settle on the ground (expected y≈{startY:F2}, got {y:F2})");

                int groundMask = 1 << LayerMask.NameToLayer("Ground");
                var check = player.transform.Find("GroundCheck");
                if (!Physics2D.OverlapBox(check.position, new Vector2(0.63f, 0.1f), 0f, groundMask))
                    errors.Add("Ground check box does not overlap the Ground layer when standing");
                Debug.Log($"[TestSceneBuilder] Drop test: player came to rest at y={y:F3} (target {startY:F3})");
            }
            finally
            {
                Physics2D.simulationMode = previousMode;
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); // discard simulated state
            }
            return errors;
        }

        private static GameObject CreateSprite(string name, Sprite sprite, Material material, Color color,
            string sortingLayer, int order, Vector2 position, Vector2 worldSize)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            if (material != null) sr.sharedMaterial = material;
            sr.color = color;
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;
            go.transform.position = position;
            Vector2 native = sprite.bounds.size;
            go.transform.localScale = new Vector3(worldSize.x / native.x, worldSize.y / native.y, 1f);
            return go;
        }

        private static int RequireLayer(string name)
        {
            int layer = LayerMask.NameToLayer(name);
            if (layer < 0) throw new System.Exception($"Layer '{name}' is missing. Check ProjectSettings/TagManager.asset.");
            return layer;
        }

        private static void AddToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == path)) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
