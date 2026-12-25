using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class ConveyorLaneView : MonoBehaviour
    {
        [SerializeField] private Transform _startPoint;
        [SerializeField] private Transform _endPoint;
        [SerializeField] private Renderer _beltRenderer;
        [SerializeField] private float _baseUvScrollSpeed = 0.25f;

        private float _uvOffsetX;

        public Vector3 StartPosition => _startPoint != null ? _startPoint.position : transform.position + Vector3.left * 4f;
        public Vector3 EndPosition => _endPoint != null ? _endPoint.position : transform.position + Vector3.right * 4f;

        public void ConfigurePoints(Transform startPoint, Transform endPoint, Renderer beltRenderer = null)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
            if (beltRenderer != null)
            {
                _beltRenderer = beltRenderer;
            }
        }

        public Vector3 GetWorldPosition(double progress)
        {
            float clamped = Mathf.Clamp01((float)progress);
            return Vector3.Lerp(StartPosition, EndPosition, clamped);
        }

        public void AdvanceBeltVisual(float deltaSeconds, double speedMultiplier, bool isPaused)
        {
            if (isPaused || _beltRenderer == null || deltaSeconds <= 0f)
            {
                return;
            }

            _uvOffsetX = (_uvOffsetX + _baseUvScrollSpeed * (float)speedMultiplier * deltaSeconds) % 1f;
            if (UnityEngine.Application.isPlaying)
            {
                _beltRenderer.material.mainTextureOffset = new Vector2(-_uvOffsetX, 0f);
            }
        }
    }
}
