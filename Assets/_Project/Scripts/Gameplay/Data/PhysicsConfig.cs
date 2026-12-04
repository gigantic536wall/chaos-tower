using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Physics numbers (Docs/ARCHITECTURE.md → ScriptableObjects). Apply() runs once at startup (initialization step 6).
    [CreateAssetMenu(menuName = "ChaosTower/Physics Config", fileName = "PhysicsConfig")]
    public sealed class PhysicsConfig : ScriptableObject
    {
        [Header("World")]
        public Vector2 gravity = new Vector2(0f, -14f);
        [Min(1)] public int stepHz = 60;
        [Min(1)] public int maxStepsPerFrame = 4;
        [Min(1)] public int velocityIterations = 10;
        [Min(1)] public int positionIterations = 4;

        [Header("Pieces")]
        [Tooltip("м/с: ниже — фигура считается неподвижной")]
        public float settleSpeed = 0.05f;
        [Tooltip("°/с: ниже — фигура не вращается")]
        public float settleAngularDeg = 5f;
        [Tooltip("с: сколько фигура должна быть неподвижной, чтобы устоять")]
        public float settleTime = 0.5f;
        [Tooltip("м/с: предел скорости падения (тонкие фигуры не проходят сквозь друг друга)")]
        public float maxFallSpeed = 14f;
        [Tooltip("кг: масса фигуры зажимается в эти пределы (разброс ≤ 1,5 раза — иначе стек дрожит)")]
        public float pieceMinMass = 0.8f;
        public float pieceMaxMass = 1.2f;

        public float StepSeconds => 1f / stepHz;

        public void Apply()
        {
            Physics2D.simulationMode = SimulationMode2D.Script; // only PhysicsStepper steps the world (D2)
            Physics2D.gravity = gravity;
            Physics2D.velocityIterations = velocityIterations;
            Physics2D.positionIterations = positionIterations;
            Physics2D.reuseCollisionCallbacks = true; // Collision2D without allocations
        }
    }
}
