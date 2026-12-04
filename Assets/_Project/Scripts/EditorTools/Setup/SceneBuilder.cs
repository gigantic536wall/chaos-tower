using System.IO;
using ChaosTower.App;
using ChaosTower.Core.Ticking;
using ChaosTower.Gameplay.Audio;
using ChaosTower.Gameplay.Aim;
using ChaosTower.Gameplay.Cameras;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Fx;
using ChaosTower.Gameplay.Sky;
using ChaosTower.Gameplay.Tower;
using ChaosTower.UI;
using ChaosTower.UI.Hud;
using ChaosTower.UI.Widgets;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaosTower.EditorTools.Setup
{
    // Builds Main.unity from code (Tools → Setup → Rebuild Scene) so the scene is reproducible: config assets,
    // greybox sprite and material, the Game root (bootstrap, tick runner), the camera rig and the World root
    // (platform 6 × 1 m with its top at y = 0, pool root, aim with its guide). Pieces: Tools → Setup → Rebuild Pieces.
    // Safe to run repeatedly.
    public static class SceneBuilder
    {
        private const string ConfigFolder = "Assets/_Project/Data/Config";
        private const string MaterialFolder = "Assets/_Project/Data/Materials";
        private const string GreyboxFolder = "Assets/_Project/Art/Sprites/Greybox";
        private const string SquarePath = GreyboxFolder + "/Square.png";
        private const string WoodMaterialPath = MaterialFolder + "/PM_Wood.physicsMaterial2D";
        private const int SquarePixels = 32;
        private const float GuideWidth = 0.06f;
        private const float RecordLineWidth = 12f;
        private const float RecordLabelX = -4.7f; // inside the narrowest frame (10 m wide)

        private static readonly Color GuideColor = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color GhostColor = new Color(1f, 1f, 1f, 0.18f);

        [MenuItem("Tools/Setup/Rebuild Scene")]
        public static void Rebuild()
        {
            // Open the scene first: opening unloads unused assets and would invalidate references loaded before it.
            Scene scene = EditorSceneManager.OpenScene(ProjectSettingsApplier.MainScenePath, OpenSceneMode.Single);
            GameConfig config = EnsureConfigs();
            Sprite square = EnsureSquareSprite();
            PhysicsMaterial2D wood = EnsureWoodMaterial();

            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "Game" || root.name == "World" || root.name == "UI" || root.name == "EventSystem")
                    Object.DestroyImmediate(root);

            CameraRig rig = SetupCamera(scene);
            AimController aim = BuildWorld(config, square, wood, out Transform piecesRoot, out PlatformView platformView);
            SkyView sky = SkyBuilder.Build(rig.Camera, aim.transform, square);
            FxDirector fx = FxBuilder.Build(aim.transform);
            RecordLineView recordLine = BuildRecordLine(square);
            UiPointerBlocker blocker = HudBuilder.Build(LocalizationBuilder.Rebuild(), out RotateButton rotateButton, out UIRoot uiRoot);

            var game = new GameObject("Game");
            var tickRunner = game.AddComponent<TickRunner>();
            var bootstrap = game.AddComponent<GameBootstrap>();
            var so = new SerializedObject(bootstrap);
            so.FindProperty("config").objectReferenceValue = config;
            so.FindProperty("tickRunner").objectReferenceValue = tickRunner;
            so.FindProperty("cameraRig").objectReferenceValue = rig;
            so.FindProperty("aimController").objectReferenceValue = aim;
            so.FindProperty("piecesRoot").objectReferenceValue = piecesRoot;
            so.FindProperty("rotateButton").objectReferenceValue = rotateButton;
            so.FindProperty("uiBlocker").objectReferenceValue = blocker;
            so.FindProperty("uiRoot").objectReferenceValue = uiRoot;
            so.FindProperty("platformView").objectReferenceValue = platformView;
            so.FindProperty("skyView").objectReferenceValue = sky;
            so.FindProperty("fxDirector").objectReferenceValue = fx;
            so.FindProperty("audioManager").objectReferenceValue = BuildAudio(game.transform);
            UiFactory.Set(uiRoot, "recordLine", recordLine);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[SceneBuilder] Main.unity пересобрана.");
        }

        private static GameConfig EnsureConfigs()
        {
            var config = AssetUtil.EnsureAsset<GameConfig>(ConfigFolder + "/GameConfig.asset");
            var so = new SerializedObject(config);
            SetIfEmpty(so, "physics", AssetUtil.EnsureAsset<PhysicsConfig>(ConfigFolder + "/PhysicsConfig.asset"));
            SetIfEmpty(so, "camera", AssetUtil.EnsureAsset<CameraConfig>(ConfigFolder + "/CameraConfig.asset"));
            SetIfEmpty(so, "input", AssetUtil.EnsureAsset<InputConfig>(ConfigFolder + "/InputConfig.asset"));
            SetIfEmpty(so, "run", AssetUtil.EnsureAsset<RunConfig>(ConfigFolder + "/RunConfig.asset"));
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return config;
        }

        private static CameraRig SetupCamera(Scene scene)
        {
            Camera camera = null;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (camera == null)
                    camera = root.GetComponentInChildren<Camera>();
            if (camera == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                camera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.78f, 0.95f);
            camera.transform.SetPositionAndRotation(new Vector3(0f, 6f, -10f), Quaternion.identity);
            var rig = camera.GetComponent<CameraRig>();
            if (rig == null) // not ??: Unity's fake null in the editor
                rig = camera.gameObject.AddComponent<CameraRig>();
            var so = new SerializedObject(rig);
            so.FindProperty("targetCamera").objectReferenceValue = camera;
            so.ApplyModifiedPropertiesWithoutUndo();
            return rig;
        }

        private static AimController BuildWorld(GameConfig config, Sprite square, PhysicsMaterial2D wood, out Transform piecesRoot,
            out PlatformView platformView)
        {
            var world = new GameObject("World");
            float width = config.run.platformWidth;

            GroundBuilder.Build(world.transform, square, width);

            var platform = new GameObject("Platform") { layer = LayerMask.NameToLayer(ProjectSettingsApplier.PlatformLayer) };
            platform.transform.SetParent(world.transform, false);
            platform.transform.localPosition = new Vector3(0f, -0.5f, 0f); // top surface at y = 0
            var platformCollider = platform.AddComponent<BoxCollider2D>();
            platformCollider.size = new Vector2(width, 1f);
            platformCollider.sharedMaterial = wood;
            GameObject platformVisual = CreateSprite("Visual", platform.transform, SkinArtBuilder.StartPlatform(width), Color.white, "Tower", 0);
            platformView = platform.AddComponent<PlatformView>();
            UiFactory.Set(platformView, "visual", platformVisual.GetComponent<SpriteRenderer>());

            piecesRoot = new GameObject("Pieces").transform;
            piecesRoot.SetParent(world.transform, false);

            var guideRoot = new GameObject("AimGuide");
            guideRoot.transform.SetParent(world.transform, false);
            GameObject line = CreateSprite("Line", guideRoot.transform, square, GuideColor, "Aim", 0);
            line.transform.localScale = new Vector3(GuideWidth, 1f, 1f);
            GameObject ghost = CreateSprite("Ghost", guideRoot.transform, square, GhostColor, "Aim", -1);
            var guide = guideRoot.AddComponent<AimGuideView>();
            var guideSo = new SerializedObject(guide);
            guideSo.FindProperty("guide").objectReferenceValue = line.GetComponent<SpriteRenderer>();
            guideSo.FindProperty("ghost").objectReferenceValue = ghost.GetComponent<SpriteRenderer>();
            guideSo.ApplyModifiedPropertiesWithoutUndo();

            var aim = world.AddComponent<AimController>();
            var aimSo = new SerializedObject(aim);
            aimSo.FindProperty("guide").objectReferenceValue = guide;
            aimSo.ApplyModifiedPropertiesWithoutUndo();
            return aim;
        }

        // Record line: a thin line across the play area and «Рекорд …» on its left (positioned by RecordLineView).
        private static RecordLineView BuildRecordLine(Sprite square)
        {
            GameObject world = GameObject.Find("World");
            var root = new GameObject("RecordLine");
            root.transform.SetParent(world.transform, false);
            GameObject line = CreateSprite("Line", root.transform, square, Color.white, "Aim", 1);
            line.transform.localScale = new Vector3(RecordLineWidth, 0.06f, 1f);
            var labelGo = new GameObject("Label");
            labelGo.transform.SetParent(root.transform, false);
            var label = labelGo.AddComponent<TextMeshPro>();
            label.text = "Рекорд";
            label.fontSize = 4f;
            label.alignment = TextAlignmentOptions.BottomLeft;
            label.rectTransform.sizeDelta = new Vector2(8f, 1f);
            label.rectTransform.pivot = new Vector2(0f, 0f);
            label.rectTransform.localPosition = new Vector3(RecordLabelX, 0.08f, 0f);
            labelGo.GetComponent<MeshRenderer>().sortingLayerName = "Aim";
            var view = root.AddComponent<RecordLineView>();
            var so = new SerializedObject(view);
            so.FindProperty("line").objectReferenceValue = line.GetComponent<SpriteRenderer>();
            so.FindProperty("label").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        // One looping music source and a small pool for effects (AudioManager plays one-shots round-robin).
        private static AudioManager BuildAudio(Transform parent)
        {
            var go = new GameObject("Audio");
            go.transform.SetParent(parent, false);
            var sources = new Object[6];
            AudioSource music = NewSource(go);
            for (int i = 0; i < sources.Length; i++)
                sources[i] = NewSource(go);
            var manager = go.AddComponent<AudioManager>();
            UiFactory.Set(manager, "music", music);
            UiFactory.SetArray(manager, "sfx", sources);
            return manager;
        }

        private static AudioSource NewSource(GameObject go)
        {
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        private static GameObject CreateSprite(string name, Transform parent, Sprite sprite, Color color, string sortingLayer, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingLayerName = sortingLayer;
            renderer.sortingOrder = order;
            return go;
        }

        private static Sprite EnsureSquareSprite()
        {
            if (!File.Exists(SquarePath))
            {
                AssetUtil.EnsureFolder(GreyboxFolder);
                var texture = new Texture2D(SquarePixels, SquarePixels, TextureFormat.RGBA32, false);
                var pixels = new Color32[SquarePixels * SquarePixels];
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = new Color32(255, 255, 255, 255);
                texture.SetPixels32(pixels);
                File.WriteAllBytes(SquarePath, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(SquarePath);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(SquarePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = SquarePixels; // 1 sprite = 1 × 1 m
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(SquarePath);
        }

        private static PhysicsMaterial2D EnsureWoodMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(WoodMaterialPath);
            if (material == null)
            {
                AssetUtil.EnsureFolder(MaterialFolder);
                material = new PhysicsMaterial2D("PM_Wood");
                AssetDatabase.CreateAsset(material, WoodMaterialPath);
            }
            material.friction = 0.7f; // Docs/GAME_DESIGN.md → материал «дерево»; MaterialData takes over in Ф2
            material.bounciness = 0f;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void SetIfEmpty(SerializedObject so, string property, Object value)
        {
            SerializedProperty p = so.FindProperty(property);
            if (p.objectReferenceValue == null)
                p.objectReferenceValue = value;
        }
    }
}
