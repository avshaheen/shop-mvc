using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Models;
using DoJoin.Web.Extend.Models.Order;
using DoJoin.Services.Extend.Api;
using DoJoin.Web.Extend.Infrastructure.Mapper;

namespace DoJoin.Web.Extend.Factories
{
    public class OrderModelFactory : IOrderModelFactory
    {
        protected readonly ILocalizationService _localizationService;
        public OrderModelFactory(
            ILocalizationService localizationService)
        {
            _localizationService = localizationService;
        }
        public async Task<CardInfoModel> PrepareOrderCardModelFactoryAsync(BaseResponseModel<CardInfoAM> response, CardInfoModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.OrderCardSearchEmpty");
                return model;
            }
            else
            {
                model.Result = response.Result;
                model.Success = true;
            }

            return model;
        }

        public async Task<OrderDetailModel> PrepareOrderDetailModelFactoryAsync(BaseResponseModel<OrderAM> response, OrderDetailModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.OrderDetailSearchEmpty");
                return model;
            }
            else
            {
                model.Result = response.Result;
                model.Success = true;
            }

            return model;
        }

        public async Task<OrderItemDetailModel> PrepareOrderItemDetailModelFactoryAsync(BaseResponseModel<OrderItemDetailAM> response, OrderItemDetailModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.OrderDetailSearchEmpty");
                return model;
            }
            else
            {
                model.Result = response.Result.ToModel<OrderItemDetailResultModel>();
                model.Result.CreationTime = model.Result.CreationTime.GetTimeWithTimeZoneValue(model.Result.TimeZone);

                if (model.Result.DurationInMinute.HasValue)
                    if (model.Result.DurationInMinute.Value > 0)
                    {
                        if (model.Result.DurationInMinute.Value >= 1440)
                            model.Result.DurationStr = $"{model.Result.DurationInMinute.Value / 24 / 60} {await _localizationService.GetResourceAsync("common.days")}";

                        else if (model.Result.DurationInMinute.Value >= 60)
                            model.Result.DurationStr = $"{model.Result.DurationInMinute.Value / 60} {await _localizationService.GetResourceAsync("common.hours")}";
                        else
                            model.Result.DurationStr = $"{model.Result.DurationInMinute.Value} {await _localizationService.GetResourceAsync("common.mins")}";
                    }

                model.Success = true;
            }

            return model;
        }

        public async Task<LastPendingOrderModel> PrepareOrderLastPendingModelFactoryAsync(BaseResponseModel<LastPendingOrderAM> response, LastPendingOrderModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.OrderDetailSearchEmpty");
                return model;
            }
            else
            {
                model.Result = response.Result;
                model.Success = true;
            }

            return model;
        }



        public async Task<TicketModel> PrepareOrderTicketModelFactoryAsync(BaseResponseModel<TicketAM> response, TicketModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.OrderDetailSearchEmpty");
                return model;
            }
            else
            {
                model.Result = response.Result;
                model.Success = true;
            }

            return model;
        }
    }
}
