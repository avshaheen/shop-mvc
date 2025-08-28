namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record LastPendingOrderAM
    {
        public DateTimeOffset ExpirationTime { get; set; }
    }
}
