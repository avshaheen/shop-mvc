
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Services.Extend.Models.Core.Cart
{
    public partial record NewCartUnitAM:BaseApiEntity
    {

        public NewCartUnitAM() {
            Customers = new List<NewUnitCustomerAM>();
        }
        public List<NewUnitCustomerAM> Customers { get; set; }
        public int UnitId { get; set; }

        public int Quantity { get; set; }



    }
}
