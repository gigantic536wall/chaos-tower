using ChaosTower.Gameplay.Data;
using UnityEditor;
using UnityEngine;
using static ChaosTower.EditorTools.Setup.AudioSynth;

namespace ChaosTower.EditorTools.Setup
{
    // Tools → Setup → Rebuild Audio: synthesizes the MVP sounds and the music loop (AudioSynth) into Audio/Sfx and
    // Audio/Music, sets their import (Vorbis, mono) and fills AudioConfig. Volumes in an existing AudioConfig are kept.
    public static class AudioBuilder
    {
        private const string SfxFolder = "Assets/_Project/Audio/Sfx";
        private const string MusicFolder = "Assets/_Project/Audio/Music";
        private const string ConfigPath = "Assets/_Project/Data/Config/AudioConfig.asset";

        [MenuItem("Tools/Setup/Rebuild Audio")]
        public static void Rebuild()
        {
            var audio = AssetUtil.EnsureAsset<AudioConfig>(ConfigPath);
            audio.impacts = new[] { Sfx("Impact0", Impact(170f, 1)), Sfx("Impact1", Impact(210f, 2)), Sfx("Impact2", Impact(250f, 3)) };
            audio.fall = Sfx("Fall", Fall());
            audio.collapse = Sfx("Collapse", Collapse());
            audio.record = Sfx("Record", Arpeggio(new[] { 3, 7, 10, 15 }, 0.09f, 0.35f, 1f));
            audio.zone = Sfx("Zone", Arpeggio(new[] { 10, 17 }, 0.22f, 0.6f, 1.4f));
            audio.coin = Sfx("Coin", Arpeggio(new[] { 14, 19 }, 0.06f, 0.1f, 0.35f));
            audio.revive = Sfx("Revive", Arpeggio(new[] { -2, 3, 7, 10, 15 }, 0.07f, 0.3f, 1f));
            audio.button = Sfx("Button", Click());
            audio.music = Music("Theme", Theme());

            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");
            if (config != null)
            {
                config.audio = audio;
                EditorUtility.SetDirty(config);
            }
            EditorUtility.SetDirty(audio);
            AssetDatabase.SaveAssets();
            Debug.Log("[AudioBuilder] Звуки и музыка собраны.");
        }

        // A wooden knock: a damped body tone, a short overtone and a click of noise.
        private static float[] Impact(float hz, int seed)
        {
            float[] buf = Buffer(0.28f);
            Add(buf, 0f, 0.28f, t => Sine(hz, t) * Env(t, 0.002f, 0.05f)
                                     + 0.45f * Sine(hz * 2.7f, t) * Env(t, 0.001f, 0.02f)
                                     + 0.6f * Noise(seed, (int)(t * Rate)) * Env(t, 0.0005f, 0.007f));
            Normalize(buf, 0.9f);
            Fade(buf);
            return buf;
        }

        // A sliding «wooo» down from 520 Hz.
        private static float[] Fall()
        {
            float[] buf = Buffer(0.55f);
            Add(buf, 0f, 0.55f, t =>
            {
                float phase = 520f * (1f - Mathf.Exp(-3f * t)) / 3f;
                return (Mathf.Sin(2f * Mathf.PI * phase) + 0.25f * Mathf.Sin(4f * Mathf.PI * phase)) * Env(t, 0.01f, 0.22f);
            });
            Normalize(buf, 0.8f);
            Fade(buf);
            return buf;
        }

        // Low rumble: smoothed noise over a 60 Hz hum.
        private static float[] Collapse()
        {
            float[] buf = Buffer(1.3f);
            float smooth = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)Rate;
                smooth += (Noise(7, i) - smooth) * 0.06f;
                buf[i] = (smooth * 3f + 0.5f * Sine(60f, t) + 0.3f * Sine(45f, t)) * Env(t, 0.05f, 0.45f);
            }
            Normalize(buf, 0.85f);
            Fade(buf);
            return buf;
        }

        // Bell notes (semitones from C5) one after another.
        private static float[] Arpeggio(int[] notes, float step, float decay, float seconds)
        {
            float[] buf = Buffer(seconds);
            for (int n = 0; n < notes.Length; n++)
            {
                float hz = Note(notes[n] + 3); // C5 = A4 + 3 semitones
                Add(buf, n * step, seconds - n * step,
                    t => (Sine(hz, t) + 0.3f * Sine(hz * 2f, t) + 0.12f * Sine(hz * 3f, t)) * Env(t, 0.004f, decay));
            }
            Normalize(buf, 0.75f);
            Fade(buf);
            return buf;
        }

        private static float[] Click()
        {
            float[] buf = Buffer(0.06f);
            Add(buf, 0f, 0.06f, t => Sine(1250f, t) * Env(t, 0.001f, 0.012f) + 0.3f * Noise(11, (int)(t * Rate)) * Env(t, 0.0005f, 0.004f));
            Normalize(buf, 0.6f);
            Fade(buf, 0.002f);
            return buf;
        }

        // 8 bars at 100 bpm (19.2 s), C – Am – F – G twice: pad, bass, plucked melody, soft hats. Seamless loop.
        private static float[] Theme()
        {
            const float bar = 2.4f, beat = 0.6f, eighth = 0.3f;
            float[] buf = Buffer(8 * bar);
            int[][] chords = { new[] { -9, -5, -2 }, new[] { -12, -9, -5 }, new[] { -16, -12, -9 }, new[] { -14, -10, -7 } };
            int[] melodyA = { 0, 2, 1, 2, 0, 2, 1, -1 };
            int[] melodyB = { 2, 1, 0, 1, 2, -1, 1, 0 };
            for (int b = 0; b < 8; b++)
            {
                int[] chord = chords[b % 4];
                float start = b * bar;
                foreach (int note in chord)
                {
                    float hz = Note(note);
                    Add(buf, start, bar + 0.3f, t => 0.06f * (Sine(hz, t) + Sine(hz * 1.003f, t))
                                                    * Mathf.Min(t / 0.3f, 1f) * Mathf.Clamp01((bar + 0.3f - t) / 0.3f), true);
                }
                float bass = Note(chord[0] - 12);
                for (int k = 0; k < 2; k++)
                    Add(buf, start + k * 2f * beat, 1.2f, t => 0.18f * Triangle(bass, t) * Env(t, 0.01f, 0.35f), true);
                int[] melody = b < 4 ? melodyA : melodyB;
                for (int k = 0; k < 8; k++)
                {
                    if (melody[k] < 0)
                        continue;
                    float hz = Note(chord[melody[k]] + 12);
                    Add(buf, start + k * eighth, 0.8f, t => 0.12f * (Sine(hz, t) + 0.25f * Sine(hz * 2f, t)) * Env(t, 0.005f, 0.18f), true);
                }
                for (int k = 0; k < 4; k++)
                {
                    int offset = Mathf.RoundToInt((start + k * beat + eighth) * Rate);
                    Add(buf, start + k * beat + eighth, 0.08f,
                        t => 0.03f * (Noise(5, offset + (int)(t * Rate)) - Noise(5, offset + (int)(t * Rate) - 1)) * Env(t, 0.001f, 0.02f), true);
                }
            }
            Normalize(buf, 0.7f);
            return buf;
        }

        private static AudioClip Sfx(string name, float[] buf) => Import($"{SfxFolder}/{name}.wav", buf, false);

        private static AudioClip Music(string name, float[] buf) => Import($"{MusicFolder}/{name}.wav", buf, true);

        private static AudioClip Import(string path, float[] buf, bool music)
        {
            WriteWav(path, buf);
            AssetDatabase.ImportAsset(path);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            importer.forceToMono = true;
            importer.loadInBackground = music;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = music ? 0.35f : 0.5f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
    }
}
