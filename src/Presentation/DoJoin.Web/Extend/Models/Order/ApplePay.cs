using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Extend.Models.Order
{
    public record ApplePay : BaseDoJoinEntityModel
    {
        public ApplePay()
        {
            Customer = new ApplePayCustomer();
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

        public ApplePayCustomer Customer { get; set; }
    }
}
