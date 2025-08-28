using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models.Order
{
    public record RequestRefundModel 
    {
        public int OrderItemId { get; set; }
    }
}
