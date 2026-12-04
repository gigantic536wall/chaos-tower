using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // The start scenery for SceneBuilder, drawn by code: tiled ground (grass with blades and flowers over soil with
    // pebbles), two tiled hill layers (trees on the near one), the sun with a halo and the platform's shadow. All
    // static world decor: nothing moves or is created at runtime. Tiles repeat seamlessly (every pattern is periodic).
    public static class GroundBuilder
    {
        private const string Folder = "Assets/_Project/Art/Sprites/Scenery";
        private const float GroundTop = -1f; // the platform's bottom
        private const float Width = 140f;

        public static void Build(Transform world, Sprite square, float platformWidth)
        {
            var root = new GameObject("Scenery").transform;
            root.SetParent(world, false);

            Tiled("Ground", root, GroundTile(), new Vector2(Width, 3f), new Vector3(0f, GroundTop, 0f), "Decor", 0);
            SpriteRenderer soil = Plain("Soil", root, square, new Color(0.36f, 0.24f, 0.15f), "Decor", -1);
            soil.transform.localPosition = new Vector3(0f, GroundTop - 3f - 10f + 0.02f, 0f);
            soil.transform.localScale = new Vector3(Width, 20f, 1f);

            Tiled("HillsFar", root, HillTile(false), new Vector2(Width, 5f), new Vector3(0f, GroundTop - 0.4f, 0f), "Sky", 6);
            Tiled("HillsNear", root, HillTile(true), new Vector2(Width, 5f), new Vector3(3f, GroundTop - 0.6f, 0f), "Sky", 7);

            SpriteRenderer sun = Plain("Sun", root, SunSprite(), Color.white, "Sky", 3);
            sun.transform.localPosition = new Vector3(3.3f, 9.6f, 0f); // clear of the HUD corners

            SpriteRenderer shadow = Plain("PlatformShadow", root, ShadowSprite(), new Color(0f, 0.05f, 0f, 0.35f), "Decor", 2);
            shadow.transform.localPosition = new Vector3(0f, GroundTop - 0.05f, 0f);
            shadow.transform.localScale = new Vector3((platformWidth + 1.6f) / 2f, 0.35f, 1f);
        }

        private static SpriteRenderer Tiled(string name, Transform parent, Sprite sprite, Vector2 size, Vector3 position,
            string layer, int order)
        {
            SpriteRenderer r = Plain(name, parent, sprite, Color.white, layer, order);
            r.drawMode = SpriteDrawMode.Tiled;
            r.tileMode = SpriteTileMode.Continuous;
            r.size = size;
            r.transform.localPosition = position;
            return r;
        }

        private static SpriteRenderer Plain(string name, Transform parent, Sprite sprite, Color color, string layer, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.color = color;
            r.sortingLayerName = layer;
            r.sortingOrder = order;
            return r;
        }

        // 4 × 3 m, pivot at the top centre (the grass line at the top), seamless horizontally.
        private static Sprite GroundTile()
        {
            const float w = 4f, h = 3f, ppu = 64f;
            return SpriteRasterizer.WriteColored(Folder + "/Ground.png", (int)(w * ppu), (int)(h * ppu), ppu, new Vector2(0.5f, 1f), p =>
            {
                float x = p.x, y = h - p.y; // y: metres below the tile top
                float surface = 0.22f + 0.05f * Mathf.Sin(x * Mathf.PI * 2f / w * 3f) + 0.03f * Mathf.Sin(x * Mathf.PI * 2f / w * 7f + 1f);
                if (y < surface)
                    return AboveGrass(x, surface - y, w);
                float depth = y - surface;
                float grassBottom = 0.42f + 0.05f * Mathf.Sin(x * Mathf.PI * 2f / w * 5f + 2f);
                if (depth < grassBottom)
                {
                    float k = depth / grassBottom;
                    Color c = Color.Lerp(new Color(0.52f, 0.82f, 0.32f), new Color(0.30f, 0.60f, 0.22f), k);
                    if (depth < 0.035f)
                        c = Color.Lerp(c, new Color(0.75f, 0.95f, 0.5f), 0.6f);
                    if (depth > grassBottom - 0.05f)
                        c *= 0.75f; // dark lip over the soil
                    return Opaque(c);
                }
                float s = Mathf.Clamp01((depth - grassBottom) / (h - grassBottom));
                Color soil = Color.Lerp(new Color(0.58f, 0.40f, 0.25f), new Color(0.38f, 0.25f, 0.16f), s);
                return Opaque(Pebble(x, y, w, soil));
            }, SpriteMeshType.FullRect);
        }

        // Blades (and a few flowers) standing up from the grass line; height = metres above the surface.
        private static Color AboveGrass(float x, float height, float w)
        {
            const int blades = 56;
            float step = w / blades;
            int i = Mathf.FloorToInt(x / step);
            float local = x - (i + 0.5f) * step;
            float bladeHeight = Mathf.Lerp(0.05f, 0.17f, Hash(i % blades, 3));
            float width = step * 0.45f * (1f - height / bladeHeight);
            if (height < bladeHeight && Mathf.Abs(local + height * (Hash(i % blades, 4) - 0.5f) * 0.6f) < width)
                return Opaque(Color.Lerp(new Color(0.42f, 0.74f, 0.28f), new Color(0.66f, 0.9f, 0.4f), height / bladeHeight));
            const int flowers = 7;
            float fStep = w / flowers;
            int f = Mathf.FloorToInt(x / fStep);
            Vector2 centre = new Vector2((f + 0.5f) * fStep + (Hash(f % flowers, 8) - 0.5f) * fStep * 0.6f, 0.13f);
            float d = (new Vector2(x, height) - centre).magnitude;
            if (d < 0.025f)
                return Opaque(new Color(1f, 0.85f, 0.25f));
            if (d < 0.06f)
            {
                float hue = Hash(f % flowers, 9);
                return Opaque(hue < 0.33f ? Color.white : hue < 0.66f ? new Color(1f, 0.55f, 0.7f) : new Color(0.7f, 0.6f, 1f));
            }
            if (Mathf.Abs(x - centre.x) < 0.012f && height < centre.y)
                return Opaque(new Color(0.3f, 0.6f, 0.25f));
            return new Color(0f, 0f, 0f, 0f);
        }

        // Rounded stones on a 0.5 m grid (periodic in the tile width).
        private static Color Pebble(float x, float y, float w, Color soil)
        {
            const float cell = 0.5f;
            int cells = Mathf.RoundToInt(w / cell);
            int cx = Mathf.FloorToInt(x / cell), cy = Mathf.FloorToInt(y / cell);
            int hx = ((cx % cells) + cells) % cells;
            if (Hash(hx * 31 + cy, 5) > 0.45f)
                return soil;
            Vector2 centre = new Vector2((cx + 0.2f + 0.6f * Hash(hx, cy + 11)) * cell, (cy + 0.2f + 0.6f * Hash(cy, hx + 13)) * cell);
            float r = Mathf.Lerp(0.04f, 0.09f, Hash(hx + 7, cy));
            float d = (new Vector2(x, y) - centre).magnitude;
            if (d > r)
                return soil * (d < r + 0.015f ? 0.85f : 1f);
            Color stone = Color.Lerp(new Color(0.62f, 0.56f, 0.5f), new Color(0.75f, 0.7f, 0.64f), Hash(hx, cy + 3));
            return y < centre.y ? Color.Lerp(stone, Color.white, 0.2f) : stone; // lit from above
        }

        // 16 × 5 m, pivot at the bottom centre; smooth periodic ridges, trees on the near layer.
        private static Sprite HillTile(bool near)
        {
            const float w = 16f, h = 5f, ppu = 32f;
            float phase = near ? 1.7f : 0f;
            Color top = near ? new Color(0.40f, 0.70f, 0.38f) : new Color(0.62f, 0.80f, 0.68f);
            Color bottom = near ? new Color(0.30f, 0.56f, 0.30f) : new Color(0.52f, 0.70f, 0.62f);
            string name = near ? "HillsNear" : "HillsFar";
            return SpriteRasterizer.WriteColored($"{Folder}/{name}.png", (int)(w * ppu), (int)(h * ppu), ppu, new Vector2(0.5f, 0f), p =>
            {
                float t = p.x / w * Mathf.PI * 2f;
                float ridge = (near ? 1.9f : 2.9f) + 0.8f * Mathf.Sin(t + phase) + 0.45f * Mathf.Sin(3f * t + 1f + phase)
                              + 0.2f * Mathf.Sin(5f * t + 2f + phase);
                float alpha = Mathf.Clamp01((ridge - p.y) * ppu + 0.5f);
                Color c = Color.Lerp(bottom, top, Mathf.Clamp01(p.y / ridge));
                if (near)
                {
                    Color tree = Trees(p, w, ridge, out float treeAlpha);
                    if (treeAlpha > alpha)
                        return new Color(tree.r, tree.g, tree.b, treeAlpha);
                }
                return new Color(c.r, c.g, c.b, alpha);
            }, SpriteMeshType.FullRect);
        }

        // Round tree crowns with a trunk, standing on the ridge at fixed places (periodic).
        private static Color Trees(Vector2 p, float w, float ridge, out float alpha)
        {
            const int count = 6;
            float step = w / count;
            int i = Mathf.FloorToInt(p.x / step);
            float cx = (i + 0.5f) * step + (Hash(i % count, 21) - 0.5f) * step * 0.5f;
            float t = cx / w * Mathf.PI * 2f;
            float baseY = 1.9f + 0.8f * Mathf.Sin(t + 1.7f) + 0.45f * Mathf.Sin(3f * t + 2.7f) + 0.2f * Mathf.Sin(5f * t + 3.7f) - 0.1f;
            float radius = Mathf.Lerp(0.45f, 0.7f, Hash(i % count, 22));
            Vector2 crown = new Vector2(cx, baseY + 0.35f + radius);
            float d = (p - crown).magnitude - radius;
            float crownAlpha = Mathf.Clamp01(0.5f - d * 32f);
            bool trunk = Mathf.Abs(p.x - cx) < 0.08f && p.y > baseY - 0.2f && p.y < crown.y;
            alpha = Mathf.Max(crownAlpha, trunk ? 1f : 0f);
            if (crownAlpha <= 0f && trunk)
                return new Color(0.42f, 0.28f, 0.18f);
            float shade = Mathf.Clamp01(0.75f + (p.y - crown.y) / radius * 0.25f - (p.x - crown.x) / radius * 0.1f);
            return new Color(0.22f, 0.5f, 0.24f) * (0.8f + 0.35f * shade);
        }

        private static Sprite SunSprite()
        {
            const float ppu = 32f, size = 5f;
            return SpriteRasterizer.WriteColored(Folder + "/Sun.png", (int)(size * ppu), (int)(size * ppu), ppu, new Vector2(0.5f, 0.5f), p =>
            {
                float d = (p - new Vector2(size / 2f, size / 2f)).magnitude;
                if (d < 1.0f)
                    return Color.Lerp(new Color(1f, 0.98f, 0.8f), new Color(1f, 0.88f, 0.45f), d);
                float glow = Mathf.Clamp01(1f - (d - 1f) / 1.5f);
                return new Color(1f, 0.95f, 0.7f, glow * glow * 0.55f);
            }, SpriteMeshType.FullRect);
        }

        // A soft ellipse, 2 × 1 m (scaled in the scene).
        private static Sprite ShadowSprite()
        {
            const float ppu = 32f;
            return SpriteRasterizer.WriteColored(Folder + "/Shadow.png", 64, 32, ppu, new Vector2(0.5f, 0.5f), p =>
            {
                Vector2 q = new Vector2((p.x - 1f) / 1f, (p.y - 0.5f) / 0.5f);
                float d = q.magnitude;
                return new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * 1.2f);
            }, SpriteMeshType.FullRect);
        }

        private static Color Opaque(Color c) => new Color(c.r, c.g, c.b, 1f);

        private static float Hash(int i, int salt)
        {
            unchecked
            {
                uint h = (uint)(i * 747796405 + salt * 2891336453);
                h = ((h >> (int)((h >> 28) + 4)) ^ h) * 277803737u;
                return ((h >> 22) ^ h) / 4294967295f;
            }
        }
    }
}
