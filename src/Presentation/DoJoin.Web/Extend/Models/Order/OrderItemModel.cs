using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models.Order
{
    public record OrderItemModel : BaseFrontResponseModel<OrderItemAM>
    {
        public OrderItemModel()
        {
            SeoSection = new SeoSectionModel();
        }
        public SeoSectionModel SeoSection { get; set; }
    }
}
