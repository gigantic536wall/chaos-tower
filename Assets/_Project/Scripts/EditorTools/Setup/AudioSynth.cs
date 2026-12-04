using System;
using System.IO;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Tiny offline synthesizer for the MVP sounds (no audio artist): mono float buffers, envelopes, simple voices,
    // deterministic noise, and a 16-bit PCM WAV writer. Editor only.
    public static class AudioSynth
    {
        public const int Rate = 22050;

        public static float[] Buffer(float seconds) => new float[Mathf.CeilToInt(seconds * Rate)];

        // Adds a voice into buf at start (seconds); samples past the end wrap around when wrap (seamless loops).
        public static void Add(float[] buf, float start, float seconds, Func<float, float> voice, bool wrap = false)
        {
            int from = Mathf.RoundToInt(start * Rate);
            int count = Mathf.CeilToInt(seconds * Rate);
            for (int i = 0; i < count; i++)
            {
                int index = from + i;
                if (index >= buf.Length)
                {
                    if (!wrap)
                        break;
                    index %= buf.Length;
                }
                buf[index] += voice(i / (float)Rate);
            }
        }

        public static float Sine(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        public static float Triangle(float hz, float t)
        {
            float phase = Mathf.Repeat(hz * t, 1f);
            return 4f * Mathf.Abs(phase - 0.5f) - 1f;
        }

        // Deterministic white noise in -1…1.
        public static float Noise(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)(i * 747796405 + seed * 2891336453);
                h = ((h >> (int)((h >> 28) + 4)) ^ h) * 277803737u;
                return (((h >> 22) ^ h) / 4294967295f) * 2f - 1f;
            }
        }

        // Linear attack, exponential decay.
        public static float Env(float t, float attack, float decay) =>
            t < attack ? t / attack : Mathf.Exp(-(t - attack) / decay);

        public static float Note(int semitonesFromA4) => 440f * Mathf.Pow(2f, semitonesFromA4 / 12f);

        public static void Normalize(float[] buf, float peak)
        {
            float max = 0.0001f;
            foreach (float s in buf)
                max = Mathf.Max(max, Mathf.Abs(s));
            float k = peak / max;
            for (int i = 0; i < buf.Length; i++)
                buf[i] *= k;
        }

        // Short fades at both ends against clicks (not for loops).
        public static void Fade(float[] buf, float seconds = 0.004f)
        {
            int n = Mathf.Min(buf.Length / 2, Mathf.CeilToInt(seconds * Rate));
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)n;
                buf[i] *= k;
                buf[buf.Length - 1 - i] *= k;
            }
        }

        public static void WriteWav(string path, float[] buf)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var stream = new FileStream(path, FileMode.Create))
            using (var w = new BinaryWriter(stream))
            {
                int bytes = buf.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + bytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1); // PCM
                w.Write((short)1); // mono
                w.Write(Rate);
                w.Write(Rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(bytes);
                foreach (float s in buf)
                    w.Write((short)Mathf.RoundToInt(Mathf.Clamp(s, -1f, 1f) * 32767f));
            }
        }
    }
}
