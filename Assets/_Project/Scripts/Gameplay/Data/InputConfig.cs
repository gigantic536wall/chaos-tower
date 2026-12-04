using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Input numbers (Docs/GAME_DESIGN.md → «Ввод и прицел»).
    [CreateAssetMenu(menuName = "ChaosTower/Input Config", fileName = "InputConfig")]
    public sealed class InputConfig : ScriptableObject
    {
        [Tooltip("м/с: A / D и стрелки")]
        public float keyboardAimSpeed = 6f;
        [Tooltip("Множитель относительного ведения пальцем: 1 = фигура сдвигается на столько же, на сколько палец")]
        public float touchSensitivity = 1f;
        [Tooltip("с: после касания мышь игнорируется (браузеры дублируют касания событиями мыши)")]
        public float mouseIgnoreAfterTouch = 1f;
        [Tooltip("с: анимация поворота фигуры в руке на 90°")]
        public float rotateAnimSeconds = 0.1f;
    }
}
