using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models.Home
{
    public record D013000Model
    {
        public OrderAM PenddingOrder { get; set; }

        public HomeSectionAM HomeSection { get; set; }

    }
}
