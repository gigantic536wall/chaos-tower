using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Camera framing (Docs/GAME_DESIGN.md → «Забег»). The platform's top surface is world y = 0.
    [CreateAssetMenu(menuName = "ChaosTower/Camera Config", fileName = "CameraConfig")]
    public sealed class CameraConfig : ScriptableObject
    {
        [Tooltip("Доля высоты экрана, на которой держится вершина башни")]
        [Range(0.3f, 0.9f)] public float topAnchor = 0.6f;
        [Tooltip("м: ширина кадра не меньше этой в любой ориентации")]
        public float minWorldWidth = 10f;
        [Tooltip("м: высота кадра не меньше этой (в альбоме ширина получается больше, по бокам — небо)")]
        public float minWorldHeight = 16f;
        [Tooltip("Доля высоты экрана, ниже которой не опускается верх платформы (камера не смотрит в землю)")]
        [Range(0.05f, 0.5f)] public float platformScreenY = 0.2f;
        [Tooltip("с: плавность подъёма за вершиной")]
        public float followSmoothTime = 0.25f;
        [Tooltip("Во сколько раз камера отъезжает при обвале (Ф3)")]
        public float collapseZoomOut = 1.5f;
    }
}
