using System;
using DG.Tweening;
using GreenFactory.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GreenFactory.Presentation
{
    public sealed class HUDView : MonoBehaviour, IHUDView
    {
        [Header("Top HUD Texts")]
        [SerializeField] private TMP_Text _goldText;
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private TMP_Text _burstText;
        [SerializeField] private TMP_Text _phaseText;
        [SerializeField] private TMP_Text _restCountdownText;

        [Header("Bin Capacity Texts")]
        [SerializeField] private TMP_Text _organicBinText;
        [SerializeField] private TMP_Text _recyclableBinText;
        [SerializeField] private TMP_Text _hazardousBinText;

        [Header("Buttons & Overlays")]
        [SerializeField] private Button _skipRestButton;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private GameObject _pausedOverlay;

        [Header("Warning Flash Colors")]
        [SerializeField] private Color _normalRestColor = Color.white;
        [SerializeField] private Color _warningRestColor = new Color(1f, 0.35f, 0.25f, 1f);

        private Tween _restFlashTween;
        private bool _isWarningFlashing;

        public event Action OnSkipRestClicked;
        public event Action OnPauseClicked;
        public event Action OnResumeClicked;

        private void Awake()
        {
            if (_skipRestButton != null)
            {
                _skipRestButton.onClick.AddListener(() => OnSkipRestClicked?.Invoke());
            }

            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(() => OnPauseClicked?.Invoke());
            }

            if (_resumeButton != null)
            {
                _resumeButton.onClick.AddListener(() => OnResumeClicked?.Invoke());
            }
        }

        private void OnDestroy()
        {
            _restFlashTween?.Kill();
            _restFlashTween = null;

            if (_skipRestButton != null)
            {
                _skipRestButton.onClick.RemoveAllListeners();
            }

            if (_pauseButton != null)
            {
                _pauseButton.onClick.RemoveAllListeners();
            }

            if (_resumeButton != null)
            {
                _resumeButton.onClick.RemoveAllListeners();
            }
        }

        public void SetGold(int gold)
        {
            if (_goldText != null)
            {
                _goldText.text = $"{gold}g";
            }
        }

        public void SetScore(int score)
        {
            if (_scoreText != null)
            {
                _scoreText.text = score.ToString();
            }
        }

        public void SetBurstIndex(int burstIndex)
        {
            if (_burstText != null)
            {
                _burstText.text = $"Burst {burstIndex}";
            }
        }

        public void SetPhaseText(string phaseText)
        {
            if (_phaseText != null)
            {
                _phaseText.text = phaseText ?? string.Empty;
            }
        }

        public void SetRestCountdown(double remainingSeconds, bool visible, bool isWarning)
        {
            if (_restCountdownText == null)
            {
                return;
            }

            _restCountdownText.gameObject.SetActive(visible);
            if (!visible)
            {
                StopRestWarningFlash();
                return;
            }

            _restCountdownText.text = $"{Mathf.CeilToInt((float)remainingSeconds)}s";

            if (isWarning && !_isWarningFlashing)
            {
                StartRestWarningFlash();
            }
            else if (!isWarning && _isWarningFlashing)
            {
                StopRestWarningFlash();
            }
        }

        public void SetSkipRestVisible(bool visible)
        {
            if (_skipRestButton != null)
            {
                _skipRestButton.gameObject.SetActive(visible);
            }
        }

        public void SetBinCapacity(TrashCategory category, int current, int capacity, bool isWarning, bool isFull)
        {
            TMP_Text target = category switch
            {
                TrashCategory.Organic => _organicBinText,
                TrashCategory.Recyclable => _recyclableBinText,
                TrashCategory.Hazardous => _hazardousBinText,
                _ => null
            };

            if (target == null)
            {
                return;
            }

            target.text = $"{current}/{capacity}";
            if (isFull)
            {
                target.color = _warningRestColor;
            }
            else if (isWarning)
            {
                target.color = new Color(1f, 0.78f, 0.25f, 1f);
            }
            else
            {
                target.color = _normalRestColor;
            }
        }

        public void SetPausedOverlay(bool isPaused)
        {
            if (_pausedOverlay != null)
            {
                _pausedOverlay.SetActive(isPaused);
            }
        }

        private void StartRestWarningFlash()
        {
            _isWarningFlashing = true;
            _restFlashTween?.Kill();
            _restCountdownText.color = _normalRestColor;

            _restFlashTween = _restCountdownText.DOColor(_warningRestColor, 0.35f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnKill(() => _restFlashTween = null);
        }

        private void StopRestWarningFlash()
        {
            _isWarningFlashing = false;
            _restFlashTween?.Kill();
            _restFlashTween = null;
            if (_restCountdownText != null)
            {
                _restCountdownText.color = _normalRestColor;
            }
        }
    }
}
