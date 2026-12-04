using ChaosTower.Gameplay;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ChaosTower.EditorTools
{
    // Applies the project settings from Docs/ARCHITECTURE.md (WebGL, URP 2D, Physics 2D, layers) in one click,
    // so they are reproducible instead of being clicked by hand. Safe to run repeatedly.
    public static class ProjectSettingsApplier
    {
        public const string MainScenePath = "Assets/_Project/Scenes/Main.unity";

        private const string ProductName = "Chaos Tower";
        // Do not change after release: persistent data paths depend on it.
        private const string CompanyName = "gigantic536wall";

        private const string PcPipelinePath = "Assets/Settings/PC_RPAsset.asset";
        private const string MobilePipelinePath = "Assets/Settings/Mobile_RPAsset.asset";
        // One 2D renderer for both quality levels: Sprite-Unlit, no 2D lights, no post-processing (D15).
        private const string RendererPath = "Assets/Settings/Renderer2D.asset";
        private const string ProjectWideInputActionsKey = "com.unity.input.settings.actions";

        private const int MaxMemoryMb = 512;

        public const string PlatformLayer = ProjectLayers.Platform;
        public const string PieceLayer = ProjectLayers.Piece;
        public const string KillZoneLayer = ProjectLayers.KillZone;
        private static readonly string[] UserLayers = { PlatformLayer, PieceLayer, KillZoneLayer };
        // Back to front; Default stays between the background and the tower.
        private static readonly string[] SortingLayers = { "Sky", "Decor", "Default", "Tower", "Aim", "FX" };

        // Project-wide defaults; at runtime PhysicsConfig.Apply() sets the same values from data (D2).
        private static readonly Vector2 Gravity = new Vector2(0f, -14f);
        private const int VelocityIterations = 10;
        private const int PositionIterations = 4;

        [MenuItem("Tools/Apply Project Settings")]
        public static void Apply()
        {
            ApplyPlayerSettings();
            ApplyWebGLSettings();
            Renderer2DData renderer = EnsureRenderer();
            ApplyPipelineAsset(PcPipelinePath, renderer, renderScale: 1f);
            ApplyPipelineAsset(MobilePipelinePath, renderer, renderScale: 0.85f);
            ApplyLayers();
            ApplyPhysics();
            EnsureMainScene();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
            EditorBuildSettings.RemoveConfigObject(ProjectWideInputActionsKey);
            AssetDatabase.SaveAssets();

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

            Debug.Log("[ProjectSettingsApplier] Настройки проекта применены.");
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.runInBackground = false;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SplashScreen.show = false; // allowed on every plan since Unity 6: faster start
            PlayerSettings.SplashScreen.showUnityLogo = false; // otherwise the logo texture still ships
            // As PluginYG2's build profile (Platforms/YandexGames) sets them anyway: Minimal stripping (the plugin uses
            // reflection) and the default graphics API (WebGL 2 in Unity 6). Kept equal, so builds do not flip them.
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Minimal);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, true);
            EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2; // skin atlases: one texture per run
        }

        private static void ApplyWebGLSettings()
        {
            // PluginYG2 template with our rules (full window, no selection or long-tap menu, DPR <= 2, LAN = local).
            PlayerSettings.WebGL.template = "PROJECT:YandexGames";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true; // without it the build does not start on Yandex
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace; // as PluginYG2's build profile
            PlayerSettings.WebGL.maximumMemorySize = MaxMemoryMb;
        }

        private static Renderer2DData EnsureRenderer()
        {
            var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            var so = new SerializedObject(renderer);
            SetEnum(so, "m_DefaultMaterialType", 1); // Unlit: new sprites get Sprite-Unlit-Default
            SetObject(so, "m_PostProcessData", null);
            SetBool(so, "m_UseCameraSortingLayersTexture", false);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
            return renderer;
        }

        private static void ApplyPipelineAsset(string path, Renderer2DData renderer, float renderScale)
        {
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (asset == null)
            {
                Debug.LogError($"[ProjectSettingsApplier] Не найден {path}.");
                return;
            }

            var so = new SerializedObject(asset);
            SetBool(so, "m_SupportsHDR", false);
            SetInt(so, "m_MSAA", 1); // sprites have their own anti-aliased edges
            SetFloat(so, "m_RenderScale", renderScale);
            SetInt(so, "m_UpscalingFilter", 1); // Linear: Auto picks FSR, whose shader is stripped on WebGL
            SetBool(so, "m_RequireDepthTexture", false);
            SetBool(so, "m_RequireOpaqueTexture", false);
            SetBool(so, "m_MainLightShadowsSupported", false);
            SetInt(so, "m_AdditionalLightsRenderingMode", 0); // Disabled
            SetBool(so, "m_AdditionalLightShadowsSupported", false);
            SetObject(so, "m_VolumeProfile", null);
            SetEnum(so, "m_GPUResidentDrawerMode", 0); // Disabled: needs UniversalRendererData, warns with the 2D renderer

            SerializedProperty renderers = so.FindProperty("m_RendererDataList");
            if (renderers != null)
            {
                renderers.arraySize = 1;
                renderers.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            }
            SetInt(so, "m_DefaultRendererIndex", 0);

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void ApplyLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadMainAssetAtPath("ProjectSettings/TagManager.asset"));

            SerializedProperty layers = tagManager.FindProperty("layers");
            for (int i = 0; i < UserLayers.Length; i++)
                layers.GetArrayElementAtIndex(8 + i).stringValue = UserLayers[i];

            SerializedProperty sorting = tagManager.FindProperty("m_SortingLayers");
            for (int i = 0; i < SortingLayers.Length; i++)
            {
                int existing = FindSortingLayer(sorting, SortingLayers[i]);
                if (existing < 0)
                {
                    sorting.InsertArrayElementAtIndex(sorting.arraySize);
                    existing = sorting.arraySize - 1;
                    SerializedProperty added = sorting.GetArrayElementAtIndex(existing);
                    added.FindPropertyRelative("name").stringValue = SortingLayers[i];
                    added.FindPropertyRelative("uniqueID").uintValue = StableId(SortingLayers[i]);
                    added.FindPropertyRelative("locked").intValue = 0;
                }
                if (existing != i)
                    sorting.MoveArrayElement(existing, i);
            }

            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int FindSortingLayer(SerializedProperty sorting, string name)
        {
            for (int i = 0; i < sorting.arraySize; i++)
                if (sorting.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name)
                    return i;
            return -1;
        }

        // FNV-1a: the same id on every machine, never 0 (reserved for Default).
        private static uint StableId(string name)
        {
            uint hash = 2166136261;
            foreach (char c in name)
                hash = (hash ^ c) * 16777619;
            return (hash & 0x7fffffff) | 1;
        }

        private static void ApplyPhysics()
        {
            Physics2D.gravity = Gravity;
            Physics2D.velocityIterations = VelocityIterations;
            Physics2D.positionIterations = PositionIterations;
            Physics2D.simulationMode = SimulationMode2D.Script; // only PhysicsStepper steps the world (D2)
            Physics.simulationMode = SimulationMode.Script; // no 3D physics in the game

            // Only Piece × Piece and Piece × Platform collide; falls are detected by position, not by KillZone contacts.
            int platform = LayerMask.NameToLayer(PlatformLayer);
            int piece = LayerMask.NameToLayer(PieceLayer);
            int killZone = LayerMask.NameToLayer(KillZoneLayer);
            foreach (int layer in new[] { platform, piece, killZone })
                for (int other = 0; other < 32; other++)
                    Physics2D.IgnoreLayerCollision(layer, other, true);
            Physics2D.IgnoreLayerCollision(piece, piece, false);
            Physics2D.IgnoreLayerCollision(piece, platform, false);
        }

        private static void EnsureMainScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath) != null)
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, MainScenePath);
        }

        private static SerializedProperty Find(SerializedObject so, string name)
        {
            SerializedProperty property = so.FindProperty(name);
            if (property == null)
                Debug.LogError($"[ProjectSettingsApplier] В {so.targetObject.name} нет поля {name} (сменилась версия URP?).");
            return property;
        }

        private static void SetBool(SerializedObject so, string name, bool value)
        {
            SerializedProperty p = Find(so, name);
            if (p != null) p.boolValue = value;
        }

        private static void SetInt(SerializedObject so, string name, int value)
        {
            SerializedProperty p = Find(so, name);
            if (p != null) p.intValue = value;
        }

        private static void SetEnum(SerializedObject so, string name, int index)
        {
            SerializedProperty p = Find(so, name);
            if (p != null) p.enumValueIndex = index;
        }

        private static void SetFloat(SerializedObject so, string name, float value)
        {
            SerializedProperty p = Find(so, name);
            if (p != null) p.floatValue = value;
        }

        private static void SetObject(SerializedObject so, string name, Object value)
        {
            SerializedProperty p = Find(so, name);
            if (p != null) p.objectReferenceValue = value;
        }
    }
}
