namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ExtraDiscountAM
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public double? Amount { get; set; }
        public float? Percentage { get; set; }
        public double? MaxAmount { get; set; }
        public DateTimeOffset? ExpiresOn { get; set; }
        public List<long> PackageIds { get; set; }
    }
}
