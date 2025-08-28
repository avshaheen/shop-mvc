namespace DoJoin.Services.Extend.Models.Core.Order
{
    public record NewOrderOptionAM : RequestBodyModel
    {
        public int OptionId { get; set; }
        public int Quantity { get; set; }
    }
}