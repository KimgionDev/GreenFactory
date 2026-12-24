using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Game Feel preset for gameplay actions (GF-01..GF-12, GF-23) per GAME_FEEL_SPEC.md §5.1.
    /// </summary>
    [CreateAssetMenu(fileName = "GameFeelConfig", menuName = "GreenFactory/GameFeel/Game Feel Config")]
    public sealed class GameFeelConfigAsset : ScriptableObject
    {
        [Header("Bale Hit & Break (GF-02, GF-03)")]
        [SerializeField] private Vector3 _baleHitSquashScale = new Vector3(1.1f, 0.88f, 1f);
        [SerializeField] private float _baleHitDownDurationSeconds = 0.05f;
        [SerializeField] private float _baleHitRecoverDurationSeconds = 0.10f;
        [SerializeField] private string _baleHitRecoverEase = "OutBack";
        [SerializeField] private int _baleHitDustCount = 4;
        [SerializeField] private int _baleBreakShardCount = 7;

        [Header("Drag & Bin Feedback (GF-05, GF-08, GF-09)")]
        [SerializeField] private float _dragPickupScale = 1.15f;
        [SerializeField] private float _dragPickupDurationSeconds = 0.10f;
        [SerializeField] private string _dragPickupEase = "OutQuad";
        [SerializeField] private float _binBounceScale = 1.12f;
        [SerializeField] private float _binBounceDurationSeconds = 0.20f;
        [SerializeField] private int _binAcceptParticleCount = 6;
        [SerializeField] private float _binWrongShakeOffsetPx = 3f;
        [SerializeField] private float _binWrongShakeDurationSeconds = 0.16f;
        [SerializeField] private float _itemReturnDurationSeconds = 0.25f;

        public Vector3 BaleHitSquashScale => _baleHitSquashScale;
        public float BaleHitDownDurationSeconds => _baleHitDownDurationSeconds;
        public float BaleHitRecoverDurationSeconds => _baleHitRecoverDurationSeconds;
        public string BaleHitRecoverEase => _baleHitRecoverEase;
        public int BaleHitDustCount => _baleHitDustCount;
        public int BaleBreakShardCount => _baleBreakShardCount;

        public float DragPickupScale => _dragPickupScale;
        public float DragPickupDurationSeconds => _dragPickupDurationSeconds;
        public string DragPickupEase => _dragPickupEase;
        public float BinBounceScale => _binBounceScale;
        public float BinBounceDurationSeconds => _binBounceDurationSeconds;
        public int BinAcceptParticleCount => _binAcceptParticleCount;
        public float BinWrongShakeOffsetPx => _binWrongShakeOffsetPx;
        public float BinWrongShakeDurationSeconds => _binWrongShakeDurationSeconds;
        public float ItemReturnDurationSeconds => _itemReturnDurationSeconds;
    }
}
