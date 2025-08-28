namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ActivityExtraDiscountAM
    {
        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string ActivityImageUrl { get; set; }

        public string ThumbnailsAlt { get; set; }

        public double? Price { get; set; }

        public double? FinalPrice { get; set; }

        public string UnitName { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public double? Amount { get; set; }

        public float? Percentage { get; set; }

        public double? MaxAmount { get; set; }

        public DateTimeOffset? ExpiresOn { get; set; }

        public int[] PackageIds { get; set; }

    }
}

