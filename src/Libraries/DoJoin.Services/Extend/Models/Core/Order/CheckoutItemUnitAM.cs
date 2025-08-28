
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Services.Extend.Models.Core.Order
{
    public record CheckoutItemUnitAM : BaseApiEntity
    {
        public CheckoutItemUnitAM()
        {
            Customers = new List<NewUnitCustomerAM>();
        }
        public List<NewUnitCustomerAM> Customers { get; set; }
        public string Name { get; set; }

        public int Quantity { get; set; }

    }
}