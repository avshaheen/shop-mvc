using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Extend.Models.Order
{
    public record NewOrder : BaseDoJoinEntityModel
    {
        public NewOrder()
        {
            Items = new List<NewOrderItem>();
            ApplePay = new ApplePay();
        }
        public bool B2B { get; set; }

        public bool ClearCart { get; set; }

        public string DiscountCode { get; set; }

        public bool UsePoints { get; set; }

        public bool UseWallet { get; set; }

        public bool UseTabby { get; set; }

        public bool UseApplePay { get; set; }

        public string CardId { get; set; }

        public string CurrencyCode { get; set; }

        public List<NewOrderItem> Items { get; set; }

        public ApplePay ApplePay { get; set; }
    }
}
