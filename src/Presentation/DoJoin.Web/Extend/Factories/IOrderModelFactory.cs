using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Extend.Models;
using DoJoin.Web.Extend.Models.Order;
using DoJoin.Web.Extend.Models;

namespace DoJoin.Web.Extend.Factories
{
    public interface IOrderModelFactory
    {
        Task<OrderDetailModel> PrepareOrderDetailModelFactoryAsync(BaseResponseModel<OrderAM> response, OrderDetailModel model);
        Task<TicketModel> PrepareOrderTicketModelFactoryAsync(BaseResponseModel<TicketAM> response, TicketModel model);
        Task<CardInfoModel> PrepareOrderCardModelFactoryAsync(BaseResponseModel<CardInfoAM> response, CardInfoModel model);
        Task<OrderItemDetailModel> PrepareOrderItemDetailModelFactoryAsync(BaseResponseModel<OrderItemDetailAM> response, OrderItemDetailModel model);
        Task<LastPendingOrderModel> PrepareOrderLastPendingModelFactoryAsync(BaseResponseModel<LastPendingOrderAM> response, LastPendingOrderModel model);
    }
}
