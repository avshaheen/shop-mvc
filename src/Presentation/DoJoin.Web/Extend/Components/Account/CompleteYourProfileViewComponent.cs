using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Models.Profile;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class CompleteYourProfileViewComponent : DoJoinViewComponent
    {
        protected readonly IWorkContext _workContext;
        protected readonly ICustomerService _customerService;
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly IProfileModelFactory _profileModelFactory;

        public CompleteYourProfileViewComponent(
               IWorkContext workContext,
               ICustomerService customerService,
               IApiHelper apiHelper,
               AppSettings appSettings,
               IGenericAttributeService genericAttributeService,
               IProfileModelFactory profileModelFactory
       )
        {
            _workContext = workContext;
            _customerService = customerService;
            _apiHelper = apiHelper;
            _appSettings = appSettings;
            _genericAttributeService = genericAttributeService;
            _profileModelFactory = profileModelFactory;
        }

        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync(string redirectToUrl="")
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();

            var model = new ProfileModel();
            model.FirstName = currentCustomer.FirstName;
            model.LastName = currentCustomer.LastName;
            model.City = currentCustomer.City;
            model.Zip = currentCustomer.ZipPostalCode;
            model.Address = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.Address));
            model.VerifiedEmail = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.VerifiedEmail));
            model.UnverifiedEmail = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.UnverifiedEmail));
            model.RedirectToUrl = redirectToUrl;

            return View(model);
        }

    }
}