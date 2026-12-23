namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class BossRow
    {
        public int RowNumber { get; set; }
        public string BossId { get; set; }
        public int HitPoints { get; set; }
        public int TotalBales { get; set; }
        public int BalesPerBurst { get; set; }
        public double BurstDurationSeconds { get; set; }
        public double RestSeconds { get; set; }
        public int TrashPerBale { get; set; }
        public int CorrectItemsRequired { get; set; }
        public int DamagePerPassedBale { get; set; }
        public double TimeLimitSeconds { get; set; }
        public string TrashPoolId { get; set; }
        public int BaleTapCount { get; set; }
        public double BaleLifetimeSeconds { get; set; }
        public double TrashLifetimeSeconds { get; set; }
        public int NeutralizerDamage { get; set; }
        public int NeutralizerCancelBales { get; set; }
        public int NeutralizerCarryLimit { get; set; }
        public int PitHealHp { get; set; }
        public int PitBaleHealHp { get; set; }
        public double NeutralizerStunSeconds { get; set; }
        public string SkillId { get; set; }
    }
}
