using GreenFactory.Application;
using UnityEngine;
using UnityEngine.UI;

namespace GreenFactory.Bootstrap
{
    /// <summary>
    /// Routes to a configured target scene when the attached UI Button is clicked.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class SceneNavigationButton : MonoBehaviour
    {
        public enum TargetScene
        {
            MainMenu = 0,
            WorldMap = 1,
            LevelCaiRang = 2
        }

        [SerializeField] private TargetScene _targetScene = TargetScene.LevelCaiRang;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(HandleClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick()
        {
            ISceneRouter router = GameBootstrapper.Instance != null
                ? GameBootstrapper.Instance.SceneRouter
                : null;

            if (router == null)
            {
                GameLog.W("Boot", "nav_ignored", "reason=NoBootstrapper");
                return;
            }

            switch (_targetScene)
            {
                case TargetScene.MainMenu:
                    router.GoToMainMenu();
                    break;
                case TargetScene.WorldMap:
                    router.GoToWorldMap();
                    break;
                case TargetScene.LevelCaiRang:
                    router.GoToLevelCaiRang();
                    break;
            }
        }
    }
}
