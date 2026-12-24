using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Camera shake amplitude, duration, and cooldown presets per GAME_FEEL_SPEC.md §5.1.
    /// </summary>
    [CreateAssetMenu(fileName = "CameraShakeConfig", menuName = "GreenFactory/GameFeel/Camera Shake Config")]
    public sealed class CameraShakeConfigAsset : ScriptableObject
    {
        [SerializeField] private float _baleBreakAmplitudePx = 2f;
        [SerializeField] private float _baleBreakDurationSeconds = 0.15f;
        [SerializeField] private float _bossHitAmplitudePx = 3f;
        [SerializeField] private float _bossHitDurationSeconds = 0.15f;
        [SerializeField] private float _bossIntroAmplitudePx = 4f;
        [SerializeField] private float _bossIntroDurationSeconds = 0.90f;
        [SerializeField] private float _hapticCooldownMs = 100f;

        public float BaleBreakAmplitudePx => _baleBreakAmplitudePx;
        public float BaleBreakDurationSeconds => _baleBreakDurationSeconds;
        public float BossHitAmplitudePx => _bossHitAmplitudePx;
        public float BossHitDurationSeconds => _bossHitDurationSeconds;
        public float BossIntroAmplitudePx => _bossIntroAmplitudePx;
        public float BossIntroDurationSeconds => _bossIntroDurationSeconds;
        public float HapticCooldownMs => _hapticCooldownMs;
    }
}
