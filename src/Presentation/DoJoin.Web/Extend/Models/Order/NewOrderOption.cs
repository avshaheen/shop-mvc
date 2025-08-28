using DoJoin.Web.Framework.Models;
using DoJoin.Services.Extend.Models.Core.Cart;

namespace DoJoin.Web.Extend.Models.Order
{
    public record NewOrderOption : BaseDoJoinEntityModel
    {
        public int OptionId { get; set; }
        public int Quantity { get; set; }
    }
}
