using GreenFactory.Application;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GreenFactory.Bootstrap
{
    /// <summary>
    /// Routes between MainMenu, WorldMap, and Level_CaiRang with context and overlap protection.
    /// </summary>
    public sealed class SceneRouter : ISceneRouter
    {
        private const string MainMenuSceneName = "MainMenu";
        private const string WorldMapSceneName = "WorldMap";
        private const string LevelCaiRangSceneName = "Level_CaiRang";
        private const string CaiRangLevelId = "cai_rang";

        private bool _isLoading;

        public SceneRouteContext CurrentContext { get; private set; } =
            new SceneRouteContext(AccountScope.CreateGuest());

        public void GoToMainMenu(SceneRouteContext context = null)
        {
            LoadScene(MainMenuSceneName, context);
        }

        public void GoToWorldMap(SceneRouteContext context = null)
        {
            LoadScene(WorldMapSceneName, context);
        }

        public void GoToLevelCaiRang(SceneRouteContext context = null)
        {
            SceneRouteContext resolvedContext = context ?? CurrentContext;
            if (string.IsNullOrEmpty(resolvedContext.LevelId))
            {
                resolvedContext = new SceneRouteContext(resolvedContext.Account, CaiRangLevelId);
            }

            LoadScene(LevelCaiRangSceneName, resolvedContext);
        }

        private void LoadScene(string sceneName, SceneRouteContext context)
        {
            if (_isLoading)
            {
                GameLog.W("Boot", "scene_load_ignored", $"target={sceneName} reason=AlreadyLoading");
                return;
            }

            if (context != null)
            {
                CurrentContext = context;
            }

            _isLoading = true;
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null)
            {
                _isLoading = false;
                GameLog.W("Boot", "scene_load_failed", $"target={sceneName} reason=NullOperation");
                return;
            }

            string mode = CurrentContext.Account.Mode == AccountMode.Account ? "account" : "guest";
            GameLog.D(
                "Boot",
                "scene_load",
                $"target={sceneName} mode={mode} uid={CurrentContext.Account.ShortUid} level={CurrentContext.LevelId}");

            operation.completed += _ => _isLoading = false;
        }
    }
}
