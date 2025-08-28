
namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record ApplePayAM
    {
        public ApplePayAM()
        {
            Customer = new ApplePayCustomerAM();
        }
        public string Version { get; set; }

        public string Data { get; set; }

        public string Signature { get; set; }

        public string EphemeralPublicKey { get; set; }

        public string PublicKeyHash { get; set; }

        public string TransactionId { get; set; }

        public string Type { get; set; }

        public string DisplayName { get; set; }

        public string TransactionIdentifier { get; set; }

        public ApplePayCustomerAM Customer { get; set; }
    }
}