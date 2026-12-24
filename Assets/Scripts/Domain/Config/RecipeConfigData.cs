namespace GreenFactory.Domain
{
    public sealed class RecipeConfigData
    {
        public string RecipeId { get; }
        public TrashCategory InputCategory { get; }
        public string InputForm { get; }
        public int InputQuantity { get; }
        public string OutputForm { get; }
        public int OutputQuantity { get; }
        public int GoldCost { get; }

        public RecipeConfigData(
            string recipeId,
            TrashCategory inputCategory,
            string inputForm,
            int inputQuantity,
            string outputForm,
            int outputQuantity,
            int goldCost)
        {
            RecipeId = recipeId ?? string.Empty;
            InputCategory = inputCategory;
            InputForm = inputForm ?? string.Empty;
            InputQuantity = inputQuantity;
            OutputForm = outputForm ?? string.Empty;
            OutputQuantity = outputQuantity;
            GoldCost = goldCost;
        }
    }
}
