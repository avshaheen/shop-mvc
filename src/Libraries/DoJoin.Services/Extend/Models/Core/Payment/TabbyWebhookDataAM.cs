namespace DoJoin.Services.Extend.Models.Core.Payment
{
    public partial record TabbyWebhookDataAM : BaseApiEntity
    {
        public TabbyWebhookDataAM()
        {
            Order = new PaymentInfoAM();
            Captures = new List<PaymentInfoAM>();
            Refunds = new List<PaymentInfoAM>();
        }
        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset ExpiresAt { get; set; }

        public DateTimeOffset ClosedAt { get; set; }

        public string Status { get; set; }

        public bool IsTest { get; set; }

        public bool IsExpired { get; set; }

        public string Amount { get; set; }

        public string Currency { get; set; }

        public PaymentInfoAM Order { get; set; }

        public List<PaymentInfoAM> Captures { get; set; }

        public List<PaymentInfoAM> Refunds { get; set; }
    }

}

