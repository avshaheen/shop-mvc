namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record AttProductAM
    {
        public int AttractionId { get; set; }

        public int ProductId { get; set; }

        public string AttractionName { get; set; }

        public string ProductName { get; set; }

        public bool IsEventBased { get; set; }

        public string ProductDescription { get; set; }

        public string ProductBanner { get; set; }
    }
}
