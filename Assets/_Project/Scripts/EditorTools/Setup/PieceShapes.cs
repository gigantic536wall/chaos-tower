using System.Collections.Generic;
using ChaosTower.Gameplay.Data;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // The 12 MVP piece shapes (Docs/GAME_DESIGN.md → «Фигуры»), shared by PieceBuilder (colliders, mass) and
    // SkinArtBuilder (sprites). Coordinates in metres around the piece pivot. Distance() is a signed distance to the
    // outline (negative inside) used to anti-alias, outline and bevel the generated sprites.
    public static class PieceShapes
    {
        public const float Cell = 0.6f;

        public readonly struct Box
        {
            public readonly Vector2 Center;
            public readonly Vector2 Size;

            public Box(float cx, float cy, float w, float h)
            {
                Center = new Vector2(cx, cy);
                Size = new Vector2(w, h);
            }
        }

        public sealed class Spec
        {
            public string Id;
            public string Name;
            public PieceClass Class;
            public Box[] Boxes;
            public Vector2[] Polygon; // convex, counterclockwise
            public float Radius;      // > 0: drawn as a true half-disc (the collider keeps the 9-point polygon)
            public Vector2[] Outline; // composites: the outer ring (the boxes' seams are inside, not edges)

            public Rect Bounds
            {
                get
                {
                    Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
                    Vector2 max = new Vector2(float.MinValue, float.MinValue);
                    if (Boxes != null)
                        foreach (Box box in Boxes)
                        {
                            min = Vector2.Min(min, box.Center - box.Size * 0.5f);
                            max = Vector2.Max(max, box.Center + box.Size * 0.5f);
                        }
                    else
                        foreach (Vector2 p in Polygon)
                        {
                            min = Vector2.Min(min, p);
                            max = Vector2.Max(max, p);
                        }
                    return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
                }
            }

            public float Area
            {
                get
                {
                    if (Boxes == null)
                        return PolygonArea(Polygon);
                    float area = 0f;
                    foreach (Box box in Boxes)
                        area += box.Size.x * box.Size.y; // composite boxes do not overlap
                    return area;
                }
            }

            public float Distance(Vector2 p)
            {
                if (Radius > 0f)
                    return Mathf.Max((p - new Vector2(0f, -Radius * 0.5f)).magnitude - Radius, -Radius * 0.5f - p.y);
                if (Outline != null)
                    return RingDistance(Outline, p);
                if (Boxes != null && Boxes.Length == 1)
                    return RoundedBoxDistance(Boxes[0], p, VisualCorner);
                if (Boxes == null)
                    return PolygonDistance(Polygon, p);
                float d = float.MaxValue;
                foreach (Box box in Boxes)
                    d = Mathf.Min(d, BoxDistance(box, p));
                return d;
            }
        }

        public static List<Spec> All()
        {
            float half = Cell * 0.5f;
            return new List<Spec>
            {
                BoxSpec("cube", "Cube", PieceClass.Safe, 1f, 1f),
                BoxSpec("brick", "Brick", PieceClass.Safe, 1.5f, 0.75f),
                BoxSpec("plate", "Plate", PieceClass.Safe, 2f, 0.5f),
                PolygonSpec("trapezoid", "Trapezoid", PieceClass.Safe,
                    new Vector2(-0.75f, -0.375f), new Vector2(0.75f, -0.375f), new Vector2(0.4f, 0.375f), new Vector2(-0.4f, 0.375f)),
                BoxSpec("bar", "Bar", PieceClass.Safe, 2f, 1f),
                BoxSpec("column", "Column", PieceClass.Risky, 0.5f, 2f),
                PolygonSpec("triangle", "Triangle", PieceClass.Risky,
                    new Vector2(-0.7f, -0.6f), new Vector2(0.7f, -0.6f), new Vector2(0f, 0.6f)),
                // Г: a 2-cell column with one cell to the right at the bottom (bounding box 1.2 × 1.2).
                new Spec { Id = "l", Name = "L", Class = PieceClass.Risky, Boxes = new[]
                {
                    new Box(-half, 0f, Cell, 2f * Cell), new Box(half, -half, Cell, Cell),
                }, Outline = Ring(-2, -2, 2, -2, 2, 0, 0, 0, 0, 2, -2, 2) },
                // Т: 3 cells on top, stem below the middle (1.8 × 1.2).
                new Spec { Id = "t", Name = "T", Class = PieceClass.Risky, Boxes = new[]
                {
                    new Box(0f, half, 3f * Cell, Cell), new Box(0f, -half, Cell, Cell),
                }, Outline = Ring(-1, -2, 1, -2, 1, 0, 3, 0, 3, 2, -3, 2, -3, 0, -1, 0) },
                // Z: two cells on top-left, two on bottom-right (1.8 × 1.2).
                new Spec { Id = "z", Name = "Z", Class = PieceClass.Risky, Boxes = new[]
                {
                    new Box(-half, half, 2f * Cell, Cell), new Box(half, -half, 2f * Cell, Cell),
                }, Outline = Ring(-1, -2, 3, -2, 3, 0, 1, 0, 1, 2, -3, 2, -3, 0, -1, 0) },
                Round(PolygonSpec("semicircle", "Semicircle", PieceClass.Risky, Semicircle(0.75f, 9)), 0.75f),
                BoxSpec("beam", "Beam", PieceClass.Risky, 3f, 0.4f),
            };
        }

        // Corners of single-box pieces are drawn rounded (the collider stays square: the gap is under 2 cm).
        public const float VisualCorner = 0.07f;

        public static float RoundedBoxDistance(Box box, Vector2 p, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - box.Center.x), Mathf.Abs(p.y - box.Center.y)) - box.Size * 0.5f
                        + new Vector2(radius, radius);
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        public static float BoxDistance(Box box, Vector2 p)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - box.Center.x), Mathf.Abs(p.y - box.Center.y)) - box.Size * 0.5f;
            Vector2 outside = Vector2.Max(q, Vector2.zero);
            return outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f);
        }

        // Exact inside, a close bound outside (enough for a one-pixel anti-aliased edge).
        public static float PolygonDistance(Vector2[] polygon, Vector2 p)
        {
            float d = float.MinValue;
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Length];
                Vector2 edge = (b - a).normalized;
                var outward = new Vector2(edge.y, -edge.x); // counterclockwise: outside is on the right
                d = Mathf.Max(d, Vector2.Dot(p - a, outward));
            }
            return d;
        }

        // Any simple ring, convex or not: distance to the nearest edge, negative inside (even-odd test).
        public static float RingDistance(Vector2[] ring, Vector2 p)
        {
            float best = float.MaxValue;
            bool inside = false;
            for (int i = 0, j = ring.Length - 1; i < ring.Length; j = i++)
            {
                Vector2 a = ring[j], b = ring[i];
                Vector2 ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, (p - (a + ab * t)).magnitude);
                if ((b.y > p.y) != (a.y > p.y) && p.x < (a.x - b.x) * (p.y - b.y) / (a.y - b.y) + b.x)
                    inside = !inside;
            }
            return inside ? -best : best;
        }

        // Ring corners given in half-cells (Cell / 2): the composites sit on that grid.
        private static Vector2[] Ring(params int[] halfCells)
        {
            var ring = new Vector2[halfCells.Length / 2];
            for (int i = 0; i < ring.Length; i++)
                ring[i] = new Vector2(halfCells[2 * i], halfCells[2 * i + 1]) * (Cell * 0.5f);
            return ring;
        }

        public static float PolygonArea(Vector2[] points)
        {
            float sum = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Length];
                sum += a.x * b.y - b.x * a.y;
            }
            return Mathf.Abs(sum) * 0.5f;
        }

        private static Spec Round(Spec spec, float radius)
        {
            spec.Radius = radius;
            return spec;
        }

        private static Spec BoxSpec(string id, string name, PieceClass pieceClass, float w, float h) =>
            new Spec { Id = id, Name = name, Class = pieceClass, Boxes = new[] { new Box(0f, 0f, w, h) } };

        private static Spec PolygonSpec(string id, string name, PieceClass pieceClass, params Vector2[] points) =>
            new Spec { Id = id, Name = name, Class = pieceClass, Polygon = points };

        // Flat side down, round side up; the bounding box is centered on the origin.
        private static Vector2[] Semicircle(float radius, int points)
        {
            var result = new Vector2[points];
            for (int i = 0; i < points; i++)
            {
                float angle = Mathf.PI * i / (points - 1);
                result[i] = new Vector2(radius * Mathf.Cos(angle), -radius * 0.5f + radius * Mathf.Sin(angle));
            }
            return result;
        }
    }
}
