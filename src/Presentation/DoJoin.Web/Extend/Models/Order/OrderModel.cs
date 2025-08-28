using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Cart;
using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models
{
    public record OrderModel
    {
        public OrderModel()
        {
            SeoSection = new SeoSectionModel();
            Order = new BaseFrontResponseModel<List<OrderAM>>();
            CartItem = new BaseFrontResponseModel<List<CartItemAM>>();
            Ticket = new BaseFrontResponseModel<List<TicketAM>>();

        }
        public BaseFrontResponseModel<List<OrderAM>> Order { get; set; }
        public BaseFrontResponseModel<List<CartItemAM>> CartItem { get; set; }
        public BaseFrontResponseModel<List<TicketAM>> Ticket { get; set; }
        public double CartItemTotal { get; set; }
        public SeoSectionModel SeoSection { get; set; }
    }
}
