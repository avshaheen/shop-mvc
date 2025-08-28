
namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record CheckoutAM :BaseApiEntity
    {
        public CheckoutAM()
        {
            Items = new List<CheckoutItemAM>();
            Cards = new List<CardInfoAM>();
        }
        public List<CheckoutItemAM> Items { get; set; }

        public double TotalAmount { get; set; }

        public double TotalDiscount { get; set; }

        public double PaidByPoint { get; set; }

        public double PaidByWallet { get; set; }

        public double ToBePaid { get; set; }
        public double? ServiceFee { get; set; }

        public string DiscountCode { get; set; }

        public float? DiscountPercentage { get; set; }

        public TabbyState TabbyState { get; set; }
        public TabbyState TamaraState { get; set; }

        public List<CardInfoAM> Cards { get; set; }
    }
}
