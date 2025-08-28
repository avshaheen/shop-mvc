namespace DoJoin.Services.Extend.Models.Core.Payment
{
    public partial record PaymentInfoAM : BaseApiEntity
    {
        public string Amount { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
