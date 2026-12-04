using ChaosTower.Gameplay.Sky;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // The sky for SceneBuilder: fill + gradient as camera children (SkyView), and static world decor — clouds in the
    // cloud zone, stars from the stratosphere up — at fixed pseudo-random places (the same scene on every rebuild).
    public static class SkyBuilder
    {
        private const string Folder = "Assets/_Project/Art/Sprites/Sky";
        private const int CloudCount = 16;
        private const int StarCount = 140;

        public static SkyView Build(Camera camera, Transform world, Sprite square)
        {
            Transform old = camera.transform.Find("Sky");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            var sky = new GameObject("Sky");
            sky.transform.SetParent(camera.transform, false);
            sky.transform.localPosition = new Vector3(0f, 0f, 10f);
            SpriteRenderer fill = Renderer("Fill", sky.transform, square, 0);
            SpriteRenderer gradient = Renderer("Gradient", sky.transform, GradientSprite(), 1);
            var view = sky.AddComponent<SkyView>();
            UiFactory.Set(view, "targetCamera", camera);
            UiFactory.Set(view, "fill", fill);
            UiFactory.Set(view, "gradient", gradient);

            var decor = new GameObject("SkyDecor").transform;
            decor.SetParent(world, false);
            Sprite cloud = CloudSprite();
            for (int i = 0; i < CloudCount; i++)
            {
                SpriteRenderer r = Renderer("Cloud" + i, decor, cloud, 5);
                r.transform.localPosition = new Vector3(Mathf.Lerp(-13f, 13f, Hash(i, 1)), Mathf.Lerp(9f, 36f, Hash(i, 2)), 0f);
                float scale = Mathf.Lerp(0.7f, 1.4f, Hash(i, 3));
                r.transform.localScale = new Vector3(Hash(i, 4) > 0.5f ? scale : -scale, scale, 1f);
                r.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.55f, 0.9f, Hash(i, 5)));
            }
            Sprite star = StarSprite();
            for (int i = 0; i < StarCount; i++)
            {
                SpriteRenderer r = Renderer("Star" + i, decor, star, 4);
                r.transform.localPosition = new Vector3(Mathf.Lerp(-15f, 15f, Hash(i, 11)), Mathf.Lerp(34f, 160f, Hash(i, 12)), 0f);
                float scale = Mathf.Lerp(0.5f, 1.3f, Hash(i, 13));
                r.transform.localScale = new Vector3(scale, scale, 1f);
                r.color = new Color(1f, 1f, Mathf.Lerp(0.8f, 1f, Hash(i, 14)), Mathf.Lerp(0.5f, 1f, Hash(i, 15)));
            }
            return view;
        }

        private static SpriteRenderer Renderer(string name, Transform parent, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = "Sky";
            renderer.sortingOrder = order;
            return renderer;
        }

        // 1 × 1 m, white, transparent at the bottom → opaque at the top.
        private static Sprite GradientSprite() =>
            SpriteRasterizer.WriteColored(Folder + "/Gradient.png", 64, 64, 64f, new Vector2(0.5f, 0.5f),
                p => new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, p.y)), SpriteMeshType.FullRect);

        // Four overlapping puffs, 3 × 1.4 m.
        private static Sprite CloudSprite()
        {
            const float ppu = 32f;
            var puffs = new[] { new Vector3(0.75f, 0.55f, 0.5f), new Vector3(1.4f, 0.8f, 0.65f), new Vector3(2.1f, 0.6f, 0.5f), new Vector3(1.5f, 0.45f, 0.45f) };
            return SpriteRasterizer.WriteColored(Folder + "/Cloud.png", 96, 45, ppu, new Vector2(0.5f, 0.5f), p =>
            {
                float d = float.MaxValue;
                foreach (Vector3 puff in puffs)
                    d = Mathf.Min(d, ((Vector2)p - (Vector2)puff).magnitude - puff.z);
                float alpha = Mathf.Clamp01(0.5f - d * ppu);
                float shade = Mathf.Lerp(0.86f, 1f, Mathf.Clamp01(p.y / 1.1f));
                return new Color(shade, shade, Mathf.Lerp(0.92f, 1f, shade), alpha);
            });
        }

        // A small soft dot, 0.18 m.
        private static Sprite StarSprite()
        {
            const float ppu = 64f;
            return SpriteRasterizer.WriteColored(Folder + "/Star.png", 12, 12, ppu, new Vector2(0.5f, 0.5f), p =>
            {
                float r = (p - new Vector2(6f / ppu, 6f / ppu)).magnitude / (6f / ppu);
                return new Color(1f, 1f, 1f, Mathf.Clamp01(1f - r) * Mathf.Clamp01(1.4f - r));
            });
        }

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
