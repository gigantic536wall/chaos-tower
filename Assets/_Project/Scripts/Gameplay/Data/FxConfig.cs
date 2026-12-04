using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // «Feel» numbers (Docs/GAME_DESIGN.md → Ф8.5): landing dust, camera shake, the red tint of wobbling pieces, the
    // record flash. Speeds are the first-impact speed of a piece (m/s).
    [CreateAssetMenu(menuName = "ChaosTower/Fx Config", fileName = "FxConfig")]
    public sealed class FxConfig : ScriptableObject
    {
        [Header("Пыль")]
        [Tooltip("м/с: медленнее — без пыли")] public float dustMinSpeed = 1.2f;
        [Tooltip("м/с: на этой скорости — максимум частиц")] public float dustFullSpeed = 7f;
        [Min(1)] public int dustMaxParticles = 14;

        [Header("Тряска камеры (сила 0…1)")]
        [Tooltip("м/с: удар сильнее — камера вздрагивает")] public float shakeImpactSpeed = 5f;
        [Range(0f, 1f)] public float shakeImpact = 0.3f;
        [Range(0f, 1f)] public float shakeFall = 0.45f;
        [Range(0f, 1f)] public float shakeCollapse = 0.9f;
        [Tooltip("м: смещение при силе 1")] public float shakeMaxOffset = 0.3f;
        [Tooltip("Сколько силы уходит за секунду")] public float shakeDecay = 1.8f;
        [Tooltip("Гц: частота дрожи")] public float shakeFrequency = 18f;

        [Header("Качающиеся фигуры")]
        [Tooltip("°/с: устоявшая фигура вращается быстрее — подсвечивается")] public float wobbleAngularSpeed = 20f;
        public Color wobbleColor = new Color(1f, 0.45f, 0.45f, 1f);
        [Tooltip("Гц: пульсация подсветки")] public float wobblePulse = 4f;

        [Header("Вспышка рекорда")]
        [Range(0f, 1f)] public float recordFlashAlpha = 0.45f;
        public float recordFlashSeconds = 0.45f;
    }
}
