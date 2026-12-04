using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace ChaosTower.EditorTools.Setup
{
    // Tools → Setup → Build Font: the TMP font of the game — Russo One (OFL, Latin + Cyrillic, a bold display face) —
    // with a dark outline and a soft drop shadow for text over the game world, made the TMP default, so every text
    // created from code uses it. Characters Russo One lacks (— … × № …) come from a small Rubik Bold fallback holding
    // only those. Both atlases are filled once and made static: no runtime glyph generation, the TTFs stay out of the
    // build.
    public static class FontBuilder
    {
        public const string FontPath = "Assets/_Project/Art/Fonts/RussoOne-Regular.ttf";
        public const string AssetPath = "Assets/_Project/Art/Fonts/RussoOne SDF.asset";
        private const string FallbackFontPath = "Assets/_Project/Art/Fonts/Rubik-Bold.ttf";
        private const string FallbackAssetPath = "Assets/_Project/Art/Fonts/Rubik-Bold SDF.asset";
        private const string SettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        private const string Characters =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" + "«»—–…№×·•₽€";

        [MenuItem("Tools/Setup/Build Font")]
        public static void Build()
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            var fallbackFont = AssetDatabase.LoadAssetAtPath<Font>(FallbackFontPath);
            if (font == null || fallbackFont == null)
            {
                Debug.LogError($"[FontBuilder] Нет {FontPath} или {FallbackFontPath}.");
                return;
            }

            TMP_FontAsset asset = Create(font, AssetPath, "RussoOne", 1024, Characters, out string missing);
            var fallbacks = new List<TMP_FontAsset>();
            string stillMissing = "";
            if (missing.Length > 0)
            {
                TMP_FontAsset fallback = Create(fallbackFont, FallbackAssetPath, "Rubik-Bold", 256, missing, out stillMissing);
                fallbacks.Add(fallback);
            }
            else
            {
                AssetDatabase.DeleteAsset(FallbackAssetPath);
            }
            asset.fallbackFontAssetTable = fallbacks;
            EditorUtility.SetDirty(asset);

            var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(SettingsPath);
            if (settings != null)
            {
                var so = new SerializedObject(settings);
                so.FindProperty("m_defaultFontAsset").objectReferenceValue = asset;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[FontBuilder] Russo One SDF готов (шрифт по умолчанию TMP); из Rubik: «{missing}»" +
                      (stillMissing.Length > 0 ? $", нет нигде: «{stillMissing}»." : "."));
        }

        private static TMP_FontAsset Create(Font font, string path, string name, int atlas, string characters, out string missing)
        {
            AssetDatabase.DeleteAsset(path);
            TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(font, 72, 9, GlyphRenderMode.SDFAA, atlas, atlas,
                AtlasPopulationMode.Dynamic, true);
            asset.name = name + " SDF";
            AssetDatabase.CreateAsset(asset, path);
            asset.atlasTextures[0].name = name + " Atlas";
            AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
            asset.material.name = name + " Material";
            AssetDatabase.AddObjectToAsset(asset.material, asset);

            asset.TryAddCharacters(characters, out missing);
            missing ??= "";
            asset.atlasPopulationMode = AtlasPopulationMode.Static;
            Style(asset.material);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        // Dark outline + soft shadow down-right: readable over the sky, the tower and the panels.
        private static void Style(Material material)
        {
            material.EnableKeyword("OUTLINE_ON");
            material.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.16f);
            material.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.10f, 0.08f, 0.18f, 1f));
            material.SetFloat(ShaderUtilities.ID_FaceDilate, 0.06f);
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.05f, 0.03f, 0.12f, 0.55f));
            material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.35f);
            material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.45f);
            material.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.2f);
            material.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.25f);
        }
    }
}
