using DoJoin.Services.Extend.Models.Core.Cart;
using DoJoin.Services.Extend.Models;
using DoJoin.Web.Extend.Models.Cart;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Extend.Models.Order;

namespace DoJoin.Web.Extend.Factories
{
    public interface ICartItemModelFactory
    {
        Task<CheckoutModel> PrepareCheckoutModelFactoryAsync(BaseResponseModel<CheckoutAM> response, CheckoutModel model);

    }
}
