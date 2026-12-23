namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class TrashTypeRow
    {
        public int RowNumber { get; set; }
        public string TrashId { get; set; }
        public string DisplayName { get; set; }
        public string Category { get; set; }
        public int ScrapGoldPerItem { get; set; }
        public int DisposalGoldPerItem { get; set; }
        public int BlockSize { get; set; }
        public int BlocksPerSlot { get; set; }
    }
}
