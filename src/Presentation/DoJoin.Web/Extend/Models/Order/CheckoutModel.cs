using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models.Order
{
    public record CheckoutModel : BaseResultModel
    {
        public CheckoutModel()
        {
            CheckoutAM = new CheckoutAM();
        }
        public CheckoutAM CheckoutAM {  get; set; }   

        public string DiscountApplyMesage { get; set; }
        public double TotalWalletValue { get; set; }
        public string TotalWalletStr { get; set; }
        public string PointsValue { get; set; }
        public int AvailablePoints { get; set; }
        public string PointCashBackStr { get; set; }
        public double PointCashBackValue { get; set; }
        public bool AllowPay { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool ShowDiscountBox { get; set; }
        public bool ShowUsePointBox { get; set; }
        public bool ShowUseWalletBox { get; set; }
        public bool ShowDebitPaymentMethod { get; set; }
        public bool ShowTabbyPaymentMethod { get; set; }
        public bool ShowTamaraPaymentMethod { get; set; }
        public bool ShowApplePayPaymentMethod { get; set; }
        public bool BuyItNow { get; set; }
        public string OrderId { get; set; }
        public DateTimeOffset? ExpirationTime { get; set; }

        public string DiscountCode { get; set; }
        public bool UsePoints { get; set; }
        public bool UseWallet { get; set; }
        public bool UseTabby { get; set; }
        public bool UseTamara { get; set; }
        public bool UseApplePay { get; set; }
        public string CardId { get; set; }

    }
}
