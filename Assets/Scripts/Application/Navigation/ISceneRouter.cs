namespace GreenFactory.Application
{
    public interface ISceneRouter
    {
        SceneRouteContext CurrentContext { get; }
        void GoToMainMenu(SceneRouteContext context = null);
        void GoToWorldMap(SceneRouteContext context = null);
        void GoToLevelCaiRang(SceneRouteContext context = null);
    }
}
