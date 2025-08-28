namespace DoJoin.Services.Extend.Models.Core.Promotion
{
    public partial record UserDiscountAM
    {
        public string Code { get; set; }

        public DateTimeOffset CreationTime { get; set; }

        public DateTimeOffset? ExpiresOn { get; set; }

        public string Name { get; set; }

        public double? Amount { get; set; }

        public float? Percentage { get; set; }

        public int UsageCount { get; set; }

        public int UsedCount { get; set; }
    }
}
