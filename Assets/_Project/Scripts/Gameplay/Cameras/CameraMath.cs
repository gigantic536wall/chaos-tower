using ChaosTower.Gameplay.Data;
using UnityEngine;

namespace ChaosTower.Gameplay.Cameras
{
    // Pure framing math for the orthographic camera (tested without a scene).
    public static class CameraMath
    {
        private const float CollapseTopMargin = 2f;

        // Half-height that keeps at least minWorldWidth across and minWorldHeight up.
        public static float OrthographicSize(float aspect, CameraConfig config)
        {
            float byWidth = config.minWorldWidth / (2f * Mathf.Max(0.01f, aspect));
            return Mathf.Max(byWidth, config.minWorldHeight * 0.5f);
        }

        // Camera Y that puts the tower top at topAnchor of the screen, but never shows the platform top
        // higher than platformScreenY (the platform's top surface is y = 0).
        public static float TargetY(float towerTop, float orthographicSize, CameraConfig config)
        {
            float height = 2f * orthographicSize;
            float byTop = towerTop + (0.5f - config.topAnchor) * height;
            float byPlatform = (0.5f - config.platformScreenY) * height;
            return Mathf.Max(byTop, byPlatform);
        }

        // Collapse view: zoomed out by collapseZoomOut at least, and far enough to show the whole tower from the
        // platform (kept at platformScreenY) to a little above the top.
        public static float CollapseSize(float towerTop, float baseSize, CameraConfig config)
        {
            float needed = (towerTop + CollapseTopMargin) / (2f * (1f - config.platformScreenY));
            return Mathf.Max(baseSize * config.collapseZoomOut, needed);
        }

        // Camera Y that keeps the platform top at platformScreenY for the given size.
        public static float PlatformAnchoredY(float orthographicSize, CameraConfig config) =>
            (0.5f - config.platformScreenY) * 2f * orthographicSize;
    }
}
