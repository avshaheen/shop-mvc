using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Extend.Models.Order
{
    public record NewOrderUnit : BaseDoJoinEntityModel
    {
        public int UnitId { get; set; }
        public int Quantity { get; set; }
    }
}
