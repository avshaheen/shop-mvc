using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Services.Extend.Models.Core.Order
{
    public record NewOrderUnitAM : RequestBodyModel
    {
        public NewOrderUnitAM()
        {
            Customers = new List<NewUnitCustomerAM>();
        }
        public List<NewUnitCustomerAM> Customers { get; set; }
        public int UnitId { get; set; }
        public int Quantity { get; set; }
    }
}