namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class RecipeRow
    {
        public int RowNumber { get; set; }
        public string RecipeId { get; set; }
        public string InputCategory { get; set; }
        public string InputForm { get; set; }
        public int InputQuantity { get; set; }
        public string OutputForm { get; set; }
        public int OutputQuantity { get; set; }
        public int GoldCost { get; set; }
    }
}
