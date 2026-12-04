using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Procedural looks of the six skins (Docs/GAME_DESIGN.md → «Скины»). A painter colours one point of a shape from
    // its position, the signed distance to the outline (Depth = distance inside) and the outward normal. Safe and risky
    // pieces differ in tint inside every skin, so the class stays readable. Editor only: speed does not matter.
    public static class SkinPainters
    {
        public struct Point
        {
            public Vector2 P;       // metres around the pivot
            public float Depth;     // distance inside the outline, metres
            public Vector2 Normal;  // outward normal of the nearest edge
            public int Index;       // piece index (colour variety), -1 for the platform
            public bool Risky;
            public bool Platform;
            public float Height01;  // 0 at the bottom of the sprite, 1 at the top
        }

        public delegate Color Painter(in Point point);

        private static readonly Vector2 Light = new Vector2(-0.45f, 0.89f);

        public static Painter For(string skinId)
        {
            switch (skinId)
            {
                case "candy": return Candy;
                case "stone": return Stone;
                case "neon": return Neon;
                case "gold": return Gold;
                case "cubes": return Cubes;
                default: return Wood;
            }
        }

        private static Color Wood(in Point p)
        {
            Color baseColor = p.Platform ? new Color(0.45f, 0.30f, 0.18f)
                : p.Risky ? new Color(0.74f, 0.38f, 0.24f) : new Color(0.88f, 0.68f, 0.42f);
            float warp = Fbm(p.P * new Vector2(0.8f, 3f) + Seed(p.Index), 3) * 2.2f;
            float rings = Mathf.Abs(Mathf.Sin((p.P.y * 7f + warp) * Mathf.PI));
            Color c = Color.Lerp(baseColor * 0.82f, baseColor, Mathf.SmoothStep(0f, 1f, rings));
            if (p.Platform)
                c *= Mathf.Repeat(p.P.x, 1f) < 0.03f ? 0.7f : 1f; // planks
            return Finish(c, p, 0.035f, new Color(0.30f, 0.17f, 0.08f), 0.08f, 0.22f);
        }

        private static Color Candy(in Point p)
        {
            Color baseColor = p.Platform ? new Color(0.45f, 0.26f, 0.18f)
                : p.Risky ? new Color(0.98f, 0.52f, 0.68f) : new Color(0.52f, 0.86f, 0.74f);
            Color c = baseColor;
            if (!p.Platform && Mathf.Repeat((p.P.x + p.P.y) * 2.4f, 1f) < 0.32f)
                c = Color.Lerp(c, Color.white, 0.65f);
            if (p.Platform && Mathf.Repeat(p.P.x * 1.5f, 1f) < 0.06f)
                c *= 0.75f; // chocolate segments
            float gloss = Mathf.Clamp01(1f - Mathf.Abs(p.Depth - 0.12f) / 0.05f) * Mathf.Clamp01(p.Normal.y);
            c = Color.Lerp(c, Color.white, gloss * 0.6f);
            return Finish(c, p, 0.04f, baseColor * 0.6f, 0.06f, 0.15f);
        }

        private static Color Stone(in Point p)
        {
            Color baseColor = p.Platform ? new Color(0.42f, 0.42f, 0.45f)
                : p.Risky ? new Color(0.64f, 0.55f, 0.49f) : new Color(0.62f, 0.66f, 0.71f);
            Vector2 q = p.P + Seed(p.Index);
            float speckle = Fbm(q * 9f, 3);
            Color c = baseColor * (0.85f + 0.3f * speckle);
            float crack = VoronoiEdge(q * 2.2f);
            if (crack < 0.035f)
                c *= 0.65f;
            return Finish(c, p, 0.03f, baseColor * 0.45f, 0.09f, 0.3f);
        }

        private static Color Neon(in Point p)
        {
            Color glow = p.Platform ? new Color(0.55f, 0.35f, 1f)
                : p.Risky ? new Color(1f, 0.28f, 0.78f) : new Color(0.2f, 0.92f, 1f);
            var fill = new Color(0.11f, 0.08f, 0.22f);
            if (p.Platform && p.Normal.y < 0.5f)
                glow *= 0.5f; // only the top edge of the platform shines fully
            float line = Mathf.Clamp01(1f - Mathf.Abs(p.Depth - 0.05f) / 0.035f);
            float halo = Mathf.Exp(-p.Depth / 0.16f) * 0.75f;
            Color c = fill + glow * halo;
            c = Color.Lerp(c, Color.Lerp(glow, Color.white, 0.35f), line);
            if (Mathf.Repeat(p.P.y * 6f, 1f) < 0.05f)
                c += glow * 0.06f; // faint scanlines
            c.a = 1f;
            return c;
        }

        private static Color Gold(in Point p)
        {
            Color baseColor = p.Platform ? new Color(0.72f, 0.52f, 0.16f)
                : p.Risky ? new Color(0.96f, 0.6f, 0.42f) : new Color(1f, 0.8f, 0.3f);
            Color c = baseColor * (0.85f + 0.25f * Mathf.Clamp01(p.P.y * 0.5f + 0.5f));
            float band = Mathf.Repeat(p.P.x * 0.7f + p.P.y * 0.5f + Seed(p.Index).x * 0.1f, 1.6f);
            if (band < 0.18f)
                c = Color.Lerp(c, Color.white, 0.55f * (1f - Mathf.Abs(band - 0.09f) / 0.09f));
            return Finish(c, p, 0.03f, new Color(0.52f, 0.34f, 0.06f), 0.08f, 0.35f);
        }

        private static readonly Color[] Toy =
        {
            new Color(0.93f, 0.26f, 0.24f), new Color(0.22f, 0.5f, 0.93f), new Color(0.98f, 0.8f, 0.2f),
            new Color(0.26f, 0.74f, 0.36f), new Color(0.98f, 0.55f, 0.15f), new Color(0.6f, 0.36f, 0.86f),
        };

        private static Color Cubes(in Point p)
        {
            Color baseColor = p.Platform ? new Color(0.3f, 0.62f, 0.3f) : Toy[(p.Index * 7 + (p.Risky ? 3 : 0)) % Toy.Length];
            Color c = baseColor;
            Vector2 cell = new Vector2(Mathf.Repeat(p.P.x, 0.5f) - 0.25f, Mathf.Repeat(p.P.y, 0.5f) - 0.25f);
            float stud = cell.magnitude;
            if (stud < 0.13f)
                c = Color.Lerp(c, Color.white, stud > 0.1f ? 0.05f : 0.18f);
            else if (stud < 0.15f)
                c *= 0.85f;
            return Finish(c, p, 0.03f, baseColor * 0.5f, 0.07f, 0.3f);
        }

        // Volume, then a dark outline and a bevel rim lit from the upper left: lighter towards the top, a bright line
        // along top edges, a soft shade along bottom ones; the platform gets a lit top surface over a darker front face.
        private static Color Finish(Color c, in Point p, float outline, Color outlineColor, float bevel, float bevelStrength)
        {
            if (p.Depth < outline)
                return new Color(outlineColor.r, outlineColor.g, outlineColor.b, 1f);
            c *= Mathf.Lerp(0.84f, 1.1f, p.Height01);
            if (p.Platform)
            {
                float fromTop = 0.5f - p.P.y;
                if (fromTop < 0.24f)
                    c *= 1.12f;
                else if (fromTop < 0.28f)
                    c *= 0.7f; // the edge between the top surface and the front
                else
                    c *= Mathf.Lerp(0.95f, 0.75f, (fromTop - 0.28f) / 0.72f);
            }
            if (p.Normal.y > 0.6f && p.Depth < outline + 0.025f)
                c = Color.Lerp(c, Color.white, 0.5f);
            else if (p.Normal.y < -0.6f && p.Depth < outline + 0.07f)
                c *= 0.8f;
            if (p.Depth < outline + bevel)
            {
                float facing = Vector2.Dot(p.Normal, Light);
                float k = 1f - (p.Depth - outline) / bevel;
                c = facing > 0f ? Color.Lerp(c, Color.white, facing * k * bevelStrength) : c * (1f + facing * k * bevelStrength);
            }
            c.a = 1f;
            return c;
        }

        private static Vector2 Seed(int index) => new Vector2(index * 3.71f + 1.3f, index * 1.93f + 7.1f);

        private static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
            }
        }

        private static float ValueNoise(Vector2 p)
        {
            int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
            float fx = p.x - x, fy = p.y - y;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Mathf.Lerp(Hash(x, y), Hash(x + 1, y), fx);
            float b = Mathf.Lerp(Hash(x, y + 1), Hash(x + 1, y + 1), fx);
            return Mathf.Lerp(a, b, fy);
        }

        private static float Fbm(Vector2 p, int octaves)
        {
            float sum = 0f, amplitude = 0.5f;
            for (int i = 0; i < octaves; i++)
            {
                sum += ValueNoise(p) * amplitude;
                p *= 2.03f;
                amplitude *= 0.5f;
            }
            return sum / (1f - Mathf.Pow(0.5f, octaves)); // amplitudes sum to 1 − 0.5^octaves: normalised to 0…1
        }

        // Distance to the nearest border between Voronoi cells (stone cracks).
        private static float VoronoiEdge(Vector2 p)
        {
            int cx = Mathf.FloorToInt(p.x), cy = Mathf.FloorToInt(p.y);
            float first = float.MaxValue, second = float.MaxValue;
            for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                var site = new Vector2(cx + x + Hash(cx + x, cy + y), cy + y + Hash(cy + y, cx + x + 17));
                float d = (site - p).magnitude;
                if (d < first)
                {
                    second = first;
                    first = d;
                }
                else if (d < second)
                {
                    second = d;
                }
            }
            return (second - first) * 0.5f;
        }
    }
}
