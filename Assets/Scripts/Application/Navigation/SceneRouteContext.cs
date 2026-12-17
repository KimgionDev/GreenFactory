namespace GreenFactory.Application
{
    /// <summary>
    /// Context passed across scenes via ISceneRouter.
    /// </summary>
    public sealed class SceneRouteContext
    {
        public AccountScope Account { get; }
        public string LevelId { get; }

        public SceneRouteContext(AccountScope account, string levelId = "")
        {
            Account = account ?? AccountScope.CreateGuest();
            LevelId = levelId ?? string.Empty;
        }
    }
}
