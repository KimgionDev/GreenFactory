namespace GreenFactory.Domain
{
    public sealed class GameplayRulesData
    {
        public string ConfigVersion { get; }
        public float BinWarningRatio { get; }
        public float MaxTrashSpawnProgress { get; }
        public float BossCountdownSeconds { get; }
        public int OrderFreeRefreshEveryBursts { get; }
        public float RestWarningSeconds { get; }
        public float TouchDragOffsetY { get; }

        public GameplayRulesData(
            string configVersion = "cai_rang_v3_3",
            float binWarningRatio = 0.8f,
            float maxTrashSpawnProgress = 0.7f,
            float bossCountdownSeconds = 3f,
            int orderFreeRefreshEveryBursts = 3,
            float restWarningSeconds = 3f,
            float touchDragOffsetY = -50f)
        {
            ConfigVersion = string.IsNullOrWhiteSpace(configVersion) ? "cai_rang_v3_3" : configVersion;
            BinWarningRatio = binWarningRatio;
            MaxTrashSpawnProgress = maxTrashSpawnProgress;
            BossCountdownSeconds = bossCountdownSeconds;
            OrderFreeRefreshEveryBursts = orderFreeRefreshEveryBursts;
            RestWarningSeconds = restWarningSeconds;
            TouchDragOffsetY = touchDragOffsetY;
        }
    }
}
