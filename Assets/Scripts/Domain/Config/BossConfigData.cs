namespace GreenFactory.Domain
{
    public sealed class BossConfigData
    {
        public string BossId { get; }
        public int HitPoints { get; }
        public int TotalBales { get; }
        public int BalesPerBurst { get; }
        public double BurstDurationSeconds { get; }
        public double RestSeconds { get; }
        public int TrashPerBale { get; }
        public int CorrectItemsRequired { get; }
        public int DamagePerPassedBale { get; }
        public double TimeLimitSeconds { get; }
        public string TrashPoolId { get; }
        public int BaleTapCount { get; }
        public double BaleLifetimeSeconds { get; }
        public double TrashLifetimeSeconds { get; }
        public int NeutralizerDamage { get; }
        public int NeutralizerCancelBales { get; }
        public int NeutralizerCarryLimit { get; }
        public int PitHealHp { get; }
        public int PitBaleHealHp { get; }
        public double NeutralizerStunSeconds { get; }
        public string SkillId { get; }

        public BossConfigData(
            string bossId,
            int hitPoints,
            int totalBales,
            int balesPerBurst,
            double burstDurationSeconds,
            double restSeconds,
            int trashPerBale,
            int correctItemsRequired,
            int damagePerPassedBale,
            double timeLimitSeconds,
            string trashPoolId,
            int baleTapCount,
            double baleLifetimeSeconds,
            double trashLifetimeSeconds,
            int neutralizerDamage,
            int neutralizerCancelBales,
            int neutralizerCarryLimit,
            int pitHealHp,
            int pitBaleHealHp,
            double neutralizerStunSeconds,
            string skillId)
        {
            BossId = bossId ?? string.Empty;
            HitPoints = hitPoints;
            TotalBales = totalBales;
            BalesPerBurst = balesPerBurst;
            BurstDurationSeconds = burstDurationSeconds;
            RestSeconds = restSeconds;
            TrashPerBale = trashPerBale;
            CorrectItemsRequired = correctItemsRequired;
            DamagePerPassedBale = damagePerPassedBale;
            TimeLimitSeconds = timeLimitSeconds;
            TrashPoolId = trashPoolId ?? string.Empty;
            BaleTapCount = baleTapCount;
            BaleLifetimeSeconds = baleLifetimeSeconds;
            TrashLifetimeSeconds = trashLifetimeSeconds;
            NeutralizerDamage = neutralizerDamage;
            NeutralizerCancelBales = neutralizerCancelBales;
            NeutralizerCarryLimit = neutralizerCarryLimit;
            PitHealHp = pitHealHp;
            PitBaleHealHp = pitBaleHealHp;
            NeutralizerStunSeconds = neutralizerStunSeconds;
            SkillId = skillId ?? string.Empty;
        }
    }
}
