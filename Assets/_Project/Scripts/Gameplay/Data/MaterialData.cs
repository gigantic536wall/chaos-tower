using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Physical material of a piece. MVP has one («дерево»); ice, rubber, stone, glass are v1.1 data.
    [CreateAssetMenu(menuName = "ChaosTower/Material", fileName = "Mat_")]
    public sealed class MaterialData : ScriptableObject
    {
        [Tooltip("Уникальный и неизменный после релиза")]
        public string id = "wood";
        [Range(0f, 1f)] public float friction = 0.7f;
        [Range(0f, 1f)] public float bounciness = 0f;
        [Tooltip("кг/м²: масса фигуры = площадь × плотность, зажатая в пределы PhysicsConfig")]
        public float density = 1f;

        // Called once per material when the piece pool is built (not during play).
        public PhysicsMaterial2D CreatePhysicsMaterial() =>
            new PhysicsMaterial2D("PM_" + id) { friction = friction, bounciness = bounciness };
    }
}
