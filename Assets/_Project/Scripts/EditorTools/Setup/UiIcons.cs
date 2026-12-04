using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Greybox UI icons drawn from code (white, tinted by the Image colour). Final art replaces them in Ф8.
    public sealed class UiIcons
    {
        private const string Folder = "Assets/_Project/Art/Sprites/UI";

        public Sprite Circle { get; private set; }
        public Sprite RotateCw { get; private set; }
        public Sprite Heart { get; private set; }
        public Sprite RoundedRect { get; private set; }
        public Sprite Pause { get; private set; }

        public static UiIcons Ensure()
        {
            var center = new Vector2(0.5f, 0.5f);
            return new UiIcons
            {
                Circle = SpriteRasterizer.Write(Folder + "/Circle.png", 256, 256, 256f, center,
                    p => (p - center).sqrMagnitude <= 0.25f, SpriteMeshType.FullRect),
                RotateCw = SpriteRasterizer.Write(Folder + "/RotateCw.png", 256, 256, 256f, center, InsideRotateIcon,
                    SpriteMeshType.FullRect),
                Heart = SpriteRasterizer.Write(Folder + "/Heart.png", 128, 128, 128f, center, InsideHeart, SpriteMeshType.FullRect),
                RoundedRect = SpriteRasterizer.Write(Folder + "/RoundedRect.png", 128, 128, 128f, center,
                    p => InsideRoundedRect(p, 0.25f), SpriteMeshType.FullRect, new Vector4(40f, 40f, 40f, 40f)),
                // ⏸: two rounded bars.
                Pause = SpriteRasterizer.Write(Folder + "/Pause.png", 128, 128, 128f, center,
                    p => p.y > 0.25f && p.y < 0.75f && ((p.x > 0.28f && p.x < 0.43f) || (p.x > 0.57f && p.x < 0.72f)),
                    SpriteMeshType.FullRect),
            };
        }

        // Classic heart curve (x² + y² − 1)³ − x²y³ ≤ 0 scaled into the unit square.
        private static bool InsideHeart(Vector2 point)
        {
            float x = (point.x - 0.5f) * 2.6f;
            float y = (point.y - 0.45f) * 2.6f;
            float a = x * x + y * y - 1f;
            return a * a * a - x * x * y * y * y <= 0f;
        }

        private static bool InsideRoundedRect(Vector2 point, float radius)
        {
            float dx = Mathf.Max(radius - point.x, point.x - (1f - radius), 0f);
            float dy = Mathf.Max(radius - point.y, point.y - (1f - radius), 0f);
            return dx * dx + dy * dy <= radius * radius;
        }

        // ↻: a ring open at the top right with an arrowhead pointing clockwise (unit square, center 0.5).
        private static bool InsideRotateIcon(Vector2 point)
        {
            Vector2 p = point - new Vector2(0.5f, 0.5f);
            float radius = p.magnitude;
            float angle = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;
            if (radius >= 0.25f && radius <= 0.35f && angle >= 75f && angle <= 340f)
                return true;

            const float headAngle = 75f * Mathf.Deg2Rad;
            var radial = new Vector2(Mathf.Cos(headAngle), Mathf.Sin(headAngle));
            var clockwise = new Vector2(radial.y, -radial.x);
            Vector2 a = radial * 0.16f, b = radial * 0.44f, tip = radial * 0.3f + clockwise * 0.17f;
            return SameSide(p, a, b, tip) && SameSide(p, b, tip, a) && SameSide(p, tip, a, b);
        }

        private static bool SameSide(Vector2 p, Vector2 a, Vector2 b, Vector2 reference)
        {
            float side = (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
            float refSide = (b.x - a.x) * (reference.y - a.y) - (b.y - a.y) * (reference.x - a.x);
            return side * refSide >= 0f;
        }
    }
}
