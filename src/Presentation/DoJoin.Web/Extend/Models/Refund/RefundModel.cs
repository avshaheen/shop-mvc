using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Extend.Models.Core.Refunds;

namespace DoJoin.Web.Extend.Models.Refund
{
    public record RefundModel : BaseFrontResponseModel<List<RefundRequestAM>>
    {
    }
}
