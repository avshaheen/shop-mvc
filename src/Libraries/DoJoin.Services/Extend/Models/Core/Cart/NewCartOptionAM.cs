namespace DoJoin.Services.Extend.Models.Core.Cart
{
    public partial record NewCartOptionAM :BaseApiEntity
    {
        public int OptionId { get; set; }

        public int Quantity { get; set; }
    }
}
