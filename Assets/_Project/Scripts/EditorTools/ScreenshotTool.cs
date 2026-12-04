using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools
{
    // Screenshots with the UI in Play mode, also when the Editor window is not focused (no frame is rendered then):
    // overlay canvases are switched to the main camera (on top of every sprite) for one render into a texture, then
    // switched back. Two steps, because a canvas takes its new mode and sorting only on the next Editor update:
    // Prepare(), then Capture(path, w, h) in a later call. Tools → Capture → Screenshot does both (Captures/<time>.png
    // at twice the Game view size).
    public static class ScreenshotTool
    {
        private static Canvas[] _canvases;
        private static GameObject _devPanel;
        private static int[] _layers;
        private static int[] _orders;

        [MenuItem("Tools/Capture/Screenshot")]
        public static void CaptureMenu()
        {
            if (!Prepare())
                return;
            EditorApplication.delayCall += () =>
                Capture($"Captures/screenshot_{System.DateTime.Now:yyyyMMdd_HHmmss}.png", Screen.width * 2, Screen.height * 2);
        }

        public static bool Prepare()
        {
            Camera camera = Camera.main;
            if (!Application.isPlaying || camera == null)
            {
                Debug.LogWarning("[ScreenshotTool] Нужен режим Play и главная камера.");
                return false;
            }
            Restore();
            _canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            _devPanel = GameObject.Find("DevPanel"); // debug buttons stay out of the pictures
            if (_devPanel != null)
                _devPanel.SetActive(false);
            _layers = new int[_canvases.Length];
            _orders = new int[_canvases.Length];
            for (int i = 0; i < _canvases.Length; i++)
            {
                Canvas canvas = _canvases[i];
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                {
                    _canvases[i] = null;
                    continue;
                }
                _layers[i] = canvas.sortingLayerID;
                _orders[i] = canvas.sortingOrder;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
                canvas.sortingLayerName = "FX"; // over every world sprite, as an overlay would be
                canvas.sortingOrder = 30000;
            }
            return true;
        }

        public static string Capture(string path, int width, int height)
        {
            Camera camera = Camera.main;
            if (_canvases == null || camera == null)
            {
                Debug.LogWarning("[ScreenshotTool] Сначала Prepare().");
                return null;
            }
            var target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;
            Canvas.ForceUpdateCanvases();
            foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
                text.ForceMeshUpdate(true, true);
            camera.Render();

            RenderTexture.active = target;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            camera.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(target);
            Restore();

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            Debug.Log($"[ScreenshotTool] {path} ({width}×{height}).");
            return path;
        }

        private static void Restore()
        {
            if (_devPanel != null)
                _devPanel.SetActive(true);
            _devPanel = null;
            if (_canvases == null)
                return;
            for (int i = 0; i < _canvases.Length; i++)
            {
                if (_canvases[i] == null)
                    continue;
                _canvases[i].renderMode = RenderMode.ScreenSpaceOverlay;
                _canvases[i].sortingLayerID = _layers[i];
                _canvases[i].sortingOrder = _orders[i];
            }
            _canvases = null;
        }
    }
}
