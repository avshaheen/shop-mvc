using FluentValidation;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Localization;
using DoJoin.Web.Models.Checkout;
using DoJoin.Web.Validators.Common;

namespace DoJoin.Web.Validators.Checkout;

public partial class CheckoutShippingAddressValidator : AbstractValidator<CheckoutShippingAddressModel>
{
    public CheckoutShippingAddressValidator(ILocalizationService localizationService,
        IStateProvinceService stateProvinceService,
        AddressSettings addressSettings,
        CustomerSettings customerSettings)
    {
        RuleFor(shippingAdress => shippingAdress.ShippingNewAddress).SetValidator(
            new AddressValidator(localizationService, stateProvinceService, addressSettings, customerSettings));
    }
}