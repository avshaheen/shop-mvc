using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Framework.UI.Paging;

namespace DoJoin.Web.Extend.Models.Order
{
    public record OrderCommand : BasePageableModel
    {
        public OrderStatus OrderStatuses { get; set; }
    }
}
