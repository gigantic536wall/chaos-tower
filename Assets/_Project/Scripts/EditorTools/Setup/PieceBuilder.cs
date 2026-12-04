using System.Collections.Generic;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Builds the 12 MVP pieces from code (Tools → Setup → Rebuild Pieces): the wood material, prefabs (Rigidbody2D +
    // colliders + Piece, one visual child with the start skin's sprite — skins swap it at runtime), PieceData assets
    // and PieceSet_MVP. Shapes: PieceShapes. Mass = area × density clamped to PhysicsConfig limits (D19).
    public static class PieceBuilder
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs/Pieces";
        private const string DataFolder = "Assets/_Project/Data/Pieces";
        private const string MaterialPath = "Assets/_Project/Data/Materials/Mat_Wood.asset";
        private const string SetPath = DataFolder + "/PieceSet_MVP.asset";

        [MenuItem("Tools/Setup/Rebuild Pieces")]
        public static void Rebuild()
        {
            PhysicsConfig physics = AssetDatabase.LoadAssetAtPath<PhysicsConfig>("Assets/_Project/Data/Config/PhysicsConfig.asset");
            if (physics == null)
            {
                Debug.LogError("[PieceBuilder] Нет PhysicsConfig. Сначала Tools → Setup → Rebuild Scene.");
                return;
            }

            AssetUtil.EnsureFolder(PrefabFolder);
            AssetUtil.EnsureFolder(DataFolder);
            MaterialData material = AssetUtil.EnsureAsset<MaterialData>(MaterialPath);
            int pieceLayer = LayerMask.NameToLayer(ProjectSettingsApplier.PieceLayer);

            var pieces = new List<PieceData>();
            List<PieceShapes.Spec> shapes = PieceShapes.All();
            for (int i = 0; i < shapes.Count; i++)
            {
                Piece prefab = BuildPrefab(shapes[i], SkinArtBuilder.StartSprite(shapes[i], i), material, physics, pieceLayer);
                pieces.Add(BuildData(shapes[i], prefab, material));
            }

            var set = AssetUtil.EnsureAsset<PieceSet>(SetPath);
            set.pieces = pieces.ToArray();
            EditorUtility.SetDirty(set);

            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");
            if (config != null)
            {
                config.pieceSet = set;
                EditorUtility.SetDirty(config);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[PieceBuilder] Фигур: {pieces.Count}.");
        }

        private static Piece BuildPrefab(PieceShapes.Spec spec, Sprite sprite, MaterialData material, PhysicsConfig physics,
            int layer)
        {
            var root = new GameObject("Piece_" + spec.Name) { layer = layer };
            var body = root.AddComponent<Rigidbody2D>();
            var colliders = new List<Collider2D>();

            if (spec.Boxes != null)
            {
                foreach (PieceShapes.Box box in spec.Boxes)
                {
                    var collider = root.AddComponent<BoxCollider2D>();
                    collider.offset = box.Center;
                    collider.size = box.Size;
                    colliders.Add(collider);
                }
            }
            else
            {
                var collider = root.AddComponent<PolygonCollider2D>();
                collider.pathCount = 1;
                collider.SetPath(0, spec.Polygon);
                colliders.Add(collider);
            }

            body.useAutoMass = false;
            body.mass = Mathf.Clamp(spec.Area * material.density, physics.pieceMinMass, physics.pieceMaxMass);
            body.simulated = false;

            var visual = new GameObject("Visual0") { layer = layer }; // stable name keeps fileIDs on rebuild
            visual.transform.SetParent(root.transform, false);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = "Tower";

            var piece = root.AddComponent<Piece>();
            var so = new SerializedObject(piece);
            so.FindProperty("body").objectReferenceValue = body;
            SetArray(so.FindProperty("colliders"), colliders);
            SetArray(so.FindProperty("renderers"), new List<SpriteRenderer> { renderer });
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"{PrefabFolder}/Piece_{spec.Name}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return saved.GetComponent<Piece>();
        }

        private static PieceData BuildData(PieceShapes.Spec spec, Piece prefab, MaterialData material)
        {
            var data = AssetUtil.EnsureAsset<PieceData>($"{DataFolder}/Piece_{spec.Name}.asset");
            data.id = spec.Id;
            data.nameKey = "piece." + spec.Id;
            data.prefab = prefab;
            data.pieceClass = spec.Class;
            data.material = material;
            EditorUtility.SetDirty(data);
            return data;
        }

        private static void SetArray<T>(SerializedProperty property, List<T> items) where T : Object
        {
            property.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
