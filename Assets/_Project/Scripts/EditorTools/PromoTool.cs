using System.IO;
using ChaosTower.App;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Sky;
using ChaosTower.Gameplay.Tower;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools
{
    // Store art for the Yandex console (Docs/RELEASE_CHECKLIST.md): in Play mode, Tools → Capture → Promo Art stages a
    // still tower (pieces placed in aiming mode — no physics, an exact composition with small tilts and one piece
    // falling) in a chosen skin and renders the camera without UI into Promo/icon_512.png and Promo/cover_800x470.png.
    public static class PromoTool
    {
        private static readonly string[] Pieces = { "bar", "brick", "cube", "trapezoid", "plate", "t", "column", "semicircle" };
        private static readonly float[] X = { 0f, 0.2f, -0.15f, 0.05f, 0.15f, -0.1f, 0.25f, -0.6f };
        private static readonly float[] Angle = { 0f, 0f, 2f, 0f, -1.5f, 0f, 7f, 18f };
        private static readonly float[] Gap = { 0f, 0f, 0f, 0f, 0f, 0f, 0f, 1.6f };

        [MenuItem("Tools/Capture/Promo Art")]
        public static void PromoArt() => Render("cubes");

        public static void Render(string skinId)
        {
            GameContext context = Context();
            if (context == null)
                return;
            float top = Stage(context, skinId);
            var canvas = Object.FindFirstObjectByType<Canvas>();
            canvas.enabled = false;
            Shot("Promo/icon_512.png", 512, 512, top * 0.64f, new Vector2(0f, top * 0.42f));
            Shot("Promo/cover_800x470.png", 800, 470, top * 0.62f, new Vector2(0f, top * 0.44f));
            canvas.enabled = true;
            Debug.Log("[PromoTool] Promo/icon_512.png, Promo/cover_800x470.png.");
        }

        // The tower in the skin, as still sprites; returns its top.
        public static float Stage(GameContext context, string skinId)
        {
            context.Run.GoToMenu();
            SkinData skin = System.Array.Find(context.Config.skins, s => s.id == skinId) ?? context.Config.skins[0];
            context.PiecePool.SetSkin(skin);
            Object.FindFirstObjectByType<PlatformView>()?.SendMessage("Apply", skin, SendMessageOptions.DontRequireReceiver);
            float y = 0f;
            for (int i = 0; i < Pieces.Length; i++)
            {
                PieceData data = System.Array.Find(context.Config.pieceSet.pieces, p => p.id == Pieces[i]);
                Piece piece = context.PiecePool.Get(data);
                y += Gap[i];
                piece.BeginAiming(new Vector2(X[i], y + piece.BottomOffset(0)), Angle[i]);
                y += piece.RotatedSize(0).y;
            }
            return y;
        }

        public static void Shot(string path, int width, int height, float size, Vector2 center)
        {
            Camera camera = Camera.main;
            Vector3 position = camera.transform.position;
            float oldSize = camera.orthographicSize;
            camera.transform.position = new Vector3(center.x, center.y, position.z);
            camera.orthographicSize = size;
            var target = new RenderTexture(width, height, 24);
            camera.targetTexture = target; // first: the aspect comes from the target
            Object.FindFirstObjectByType<SkyView>()?.Tick(0f); // stretch the sky over the new frame
            camera.Render();
            RenderTexture.active = target;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            camera.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(target);
            camera.transform.position = position;
            camera.orthographicSize = oldSize;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }

        private static GameContext Context()
        {
            var bootstrap = Object.FindFirstObjectByType<GameBootstrap>();
            if (!Application.isPlaying || bootstrap == null)
            {
                Debug.LogWarning("[PromoTool] Нужен режим Play.");
                return null;
            }
            return (GameContext)typeof(GameBootstrap)
                .GetField("_context", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(bootstrap);
        }
    }
}
