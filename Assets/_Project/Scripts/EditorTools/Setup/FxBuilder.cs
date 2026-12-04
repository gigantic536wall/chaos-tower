using ChaosTower.Gameplay.Fx;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // The landing dust for SceneBuilder: one world-space particle system (no emission of its own — FxDirector emits
    // bursts), a soft dot sprite drawn by code and an unlit sprite material.
    public static class FxBuilder
    {
        private const string SpritePath = "Assets/_Project/Art/Sprites/VFX/Dust.png";
        private const string MaterialPath = "Assets/_Project/Art/Materials/M_Dust.mat";

        public static FxDirector Build(Transform world)
        {
            var go = new GameObject("Fx");
            go.transform.SetParent(world, false);
            var dust = go.AddComponent<ParticleSystem>();
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = dust.main;
            main.duration = 1f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
            main.startColor = new Color(0.9f, 0.86f, 0.78f, 0.85f);
            main.gravityModifier = 0.15f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 200;

            ParticleSystem.EmissionModule emission = dust.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = dust.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.SingleSidedEdge; // a 1 m line, particles go up and out
            shape.radius = 0.5f;
            shape.randomDirectionAmount = 0.6f;

            ParticleSystem.ColorOverLifetimeModule color = dust.colorOverLifetime;
            color.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            color.color = fade;

            ParticleSystem.SizeOverLifetimeModule size = dust.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 1.7f));

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = DustMaterial();
            renderer.sortingLayerName = "FX";
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            var director = go.AddComponent<FxDirector>();
            UiFactory.Set(director, "dust", dust);
            return director;
        }

        private static Material DustMaterial()
        {
            Sprite sprite = SpriteRasterizer.WriteColored(SpritePath, 32, 32, 32f, new Vector2(0.5f, 0.5f), p =>
            {
                float r = (p - new Vector2(0.5f, 0.5f)).magnitude * 2f;
                return new Color(1f, 1f, 1f, Mathf.Clamp01(1f - r) * Mathf.Clamp01(1f - r));
            }, SpriteMeshType.FullRect);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                AssetUtil.EnsureFolder("Assets/_Project/Art/Materials");
                material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            material.mainTexture = sprite.texture;
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
