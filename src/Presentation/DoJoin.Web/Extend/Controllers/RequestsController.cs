using DoJoin.Core.Configuration;
using DoJoin.Core;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Customers;
using DoJoin.Services.Localization;
using System.IO.Packaging;
using DoJoin.Web.Extend.Models.Requests;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Extend.Models;

namespace DoJoin.Web.Extend.Controllers
{
    public class RequestsController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly IWorkContext _workContext;
        protected readonly AppSettings _appSettings;
        protected readonly ICustomerService _customerService;
        protected readonly ILocalizationService _localizationService;

        #endregion

        #region Ctor

        public RequestsController(
            IApiHelper apiHelper,
            IWorkContext workContext,
            AppSettings appSettings,
            ICustomerService customerService,
            ILocalizationService localizationService
        )
        {
            _apiHelper = apiHelper;
            _workContext = workContext;
            _appSettings = appSettings;
            _customerService = customerService;
            _localizationService = localizationService;
        }

        #endregion

        #region Methods

        [HttpPost]
        public async Task<IActionResult> Inquiry(InquiryRequestBodyModel body)
        {
            var response = await _apiHelper.RestSharpAsync<string>(
                _appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Requests/Inquiry/{body.PackageId}",
                HttpMethod.Post,
                body);

            return Json(response);
        }
        [HttpPost]
        public async Task<IActionResult> Requests(NewRequestsModel body)
        {
            var response = await _apiHelper.RestSharpAsync<string>(
                _appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Requests",
                HttpMethod.Post,
                body);

            if (response.Success)
                response.Message = await _localizationService.GetResourceAsync("Requests.received.message");
                    
            return Json(response);
        }

        #endregion
    }
}

