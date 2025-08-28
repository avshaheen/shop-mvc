using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record OrderUnitAM: BaseApiEntity
    {
        public OrderUnitAM()
        {
            Customers = new List<UnitCustomerAM>();
        }
        public List<UnitCustomerAM> Customers { get; set; }
        public string Name { get; set; }
        public int Step { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

    }
}
