using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// UI button, panel, and floating text presets (GF-15, GF-29, GF-30) per GAME_FEEL_SPEC.md §5.1.
    /// </summary>
    [CreateAssetMenu(fileName = "UIFeedbackConfig", menuName = "GreenFactory/GameFeel/UI Feedback Config")]
    public sealed class UIFeedbackConfigAsset : ScriptableObject
    {
        [Header("Button (GF-29)")]
        [SerializeField] private float _buttonPressedScale = 0.9f;
        [SerializeField] private float _buttonPressDurationSeconds = 0.08f;
        [SerializeField] private string _buttonPressEase = "InQuad";
        [SerializeField] private float _buttonReleaseDurationSeconds = 0.15f;
        [SerializeField] private string _buttonReleaseEase = "OutBack";

        [Header("Panel & Popup (GF-30)")]
        [SerializeField] private float _popupOpenStartScale = 0.92f;
        [SerializeField] private float _popupOpenDurationSeconds = 0.25f;
        [SerializeField] private string _popupOpenEase = "OutBack";
        [SerializeField] private float _popupCloseDurationSeconds = 0.15f;
        [SerializeField] private string _popupCloseEase = "InQuad";

        [Header("Floating Text & Coin Counter (GF-15)")]
        [SerializeField] private float _floatingTextRisePx = 32f;
        [SerializeField] private float _floatingTextDurationSeconds = 0.70f;
        [SerializeField] private float _goldCounterDurationSeconds = 0.25f;

        public float ButtonPressedScale => _buttonPressedScale;
        public float ButtonPressDurationSeconds => _buttonPressDurationSeconds;
        public string ButtonPressEase => _buttonPressEase;
        public float ButtonReleaseDurationSeconds => _buttonReleaseDurationSeconds;
        public string ButtonReleaseEase => _buttonReleaseEase;

        public float PopupOpenStartScale => _popupOpenStartScale;
        public float PopupOpenDurationSeconds => _popupOpenDurationSeconds;
        public string PopupOpenEase => _popupOpenEase;
        public float PopupCloseDurationSeconds => _popupCloseDurationSeconds;
        public string PopupCloseEase => _popupCloseEase;

        public float FloatingTextRisePx => _floatingTextRisePx;
        public float FloatingTextDurationSeconds => _floatingTextDurationSeconds;
        public float GoldCounterDurationSeconds => _goldCounterDurationSeconds;
    }
}
