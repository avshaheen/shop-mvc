using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Models.Order;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class OrderTicketViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IOrderModelFactory _orderModelFactory;

        public OrderTicketViewComponent(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService,
             IOrderModelFactory orderModelFactory
            )
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _orderModelFactory = orderModelFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? days)
        {
            var response = await _apiHelper.RestSharpAsync<TicketAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                        $"/Orders/Tickets?{days}", HttpMethod.Get);
            var model = await _orderModelFactory.PrepareOrderTicketModelFactoryAsync(response, new TicketModel());
            return View(model);
        }

    }
}
