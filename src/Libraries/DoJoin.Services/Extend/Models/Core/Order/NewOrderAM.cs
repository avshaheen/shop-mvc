namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record NewOrderAM  : RequestBodyModel
    {
        public NewOrderAM()
        {
            Items = new List<NewOrderItemAM>();
            ApplePay = new ApplePayAM();
        }
        public bool B2B { get; set; }

        public bool ClearCart { get; set; }

        public string DiscountCode { get; set; }

        public bool UsePoints { get; set; }

        public bool UseTabby { get; set; }
        public bool UseTamara { get; set; }

        public bool UseApplePay { get; set; }

        public string CardId { get; set; }

        public string CurrencyCode { get; set; }

        public List<NewOrderItemAM> Items { get; set; }

        public ApplePayAM ApplePay { get; set; }
    }
}
