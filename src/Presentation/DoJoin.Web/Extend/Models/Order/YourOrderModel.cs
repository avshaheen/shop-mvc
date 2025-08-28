using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models
{
    public record YourOrderModel :BaseFrontResponseModel<List<OrderAM>>
    {
        public YourOrderModel() { }
    }
}
