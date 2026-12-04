using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Automatic quality (Docs/ARCHITECTURE.md → «Бюджеты WebGL»): level by device, steps down on a slow stretch.
    [CreateAssetMenu(menuName = "ChaosTower/Quality Config", fileName = "QualityConfig")]
    public sealed class QualityConfig : ScriptableObject
    {
        [Tooltip("Уровень качества ПК (имя в Project Settings → Quality)")] public string desktopLevel = "PC";
        [Tooltip("Уровень качества телефонов и планшетов")] public string mobileLevel = "Mobile";
        [Tooltip("FPS: ниже этого игра считается тормозящей")] public float lowFps = 25f;
        [Tooltip("с подряд с низким FPS до снижения качества")] public float lowFpsSeconds = 5f;
        [Tooltip("с после старта, которые не считаются (компиляция шейдеров, загрузка)")] public float warmupSeconds = 5f;
        [Tooltip("с: кадр длиннее не считается (возврат во вкладку, реклама)")] public float maxFrameSeconds = 0.5f;
        [Tooltip("Render scale после второго снижения")] public float reducedRenderScale = 0.75f;
    }
}
