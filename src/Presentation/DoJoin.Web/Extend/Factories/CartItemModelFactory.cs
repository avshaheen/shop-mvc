using DoJoin.Services.Extend.Models;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Models.Cart;
using DoJoin.Services.Extend.Models.Core.Cart;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Extend.Models;
using DoJoin.Web.Extend.Models.Order;

namespace DoJoin.Web.Extend.Factories
{
    public class CartItemModelFactory : ICartItemModelFactory
    {
        protected readonly ILocalizationService _localizationService;

        public CartItemModelFactory(
            ILocalizationService localizationService)
        {
            _localizationService = localizationService;
        }
        public async Task<CheckoutModel> PrepareCheckoutModelFactoryAsync(BaseResponseModel<CheckoutAM> response, CheckoutModel model)
        {


            return model;
        }

    }
}
