namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ExtraDiscountBadgeAM
    {
        public bool IsNew { get; set; }
        public DateTimeOffset? ExpiresOn { get; set; }
    }
}
