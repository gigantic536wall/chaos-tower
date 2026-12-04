using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Clips and volumes (Tools → Setup → Rebuild Audio synthesizes the clips). A landing's volume and pitch follow
    // the impact speed between impactMinSpeed and impactMaxSpeed: soft taps are quiet and high, hard hits loud and low.
    [CreateAssetMenu(menuName = "ChaosTower/Audio Config", fileName = "AudioConfig")]
    public sealed class AudioConfig : ScriptableObject
    {
        public AudioClip[] impacts;
        public AudioClip fall;
        public AudioClip collapse;
        public AudioClip record;
        public AudioClip zone;
        public AudioClip coin;
        public AudioClip revive;
        public AudioClip button;
        public AudioClip music;

        [Range(0f, 1f)] public float sfxVolume = 0.8f;
        [Range(0f, 1f)] public float musicVolume = 0.35f;
        [Tooltip("м/с: тише этого удар не слышен")] public float impactMinSpeed = 0.4f;
        [Tooltip("м/с: громче этого удар не становится")] public float impactMaxSpeed = 8f;
        [Range(0f, 1f)] public float impactMinVolume = 0.2f;
        [Tooltip("Высота тона при слабом и сильном ударе")] public Vector2 impactPitch = new Vector2(1.15f, 0.85f);
        [Tooltip("с: монеты звучат не чаще")] public float coinCooldown = 0.25f;
    }
}
