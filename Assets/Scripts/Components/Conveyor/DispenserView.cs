using DG.Tweening;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class DispenserView : MonoBehaviour
    {
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private float _recoilPixels = 2f;
        [SerializeField] private float _pixelsPerUnit = 32f;
        [SerializeField] private float _recoilDurationSeconds = 0.12f;

        private Tween _recoilTween;
        private Vector3 _restLocalPosition;
        private bool _initialized;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            _recoilTween?.Kill();
            _recoilTween = null;
        }

        public void PlaySpawnRecoil()
        {
            EnsureInitialized();
            Transform target = _visualRoot != null ? _visualRoot : transform;

            _recoilTween?.Kill();
            target.localPosition = _restLocalPosition;

            float recoilWorld = _recoilPixels / Mathf.Max(1f, _pixelsPerUnit);
            float halfDuration = _recoilDurationSeconds * 0.5f;

            _recoilTween = DOTween.Sequence()
                .Append(target.DOLocalMoveX(_restLocalPosition.x - recoilWorld, halfDuration).SetEase(Ease.OutQuad))
                .Append(target.DOLocalMoveX(_restLocalPosition.x, halfDuration).SetEase(Ease.InOutQuad))
                .SetLink(gameObject)
                .OnKill(() => _recoilTween = null);
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            Transform target = _visualRoot != null ? _visualRoot : transform;
            _restLocalPosition = target.localPosition;
            _initialized = true;
        }
    }
}
