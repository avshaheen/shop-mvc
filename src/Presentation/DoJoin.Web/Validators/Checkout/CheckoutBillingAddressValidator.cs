using FluentValidation;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Localization;
using DoJoin.Web.Models.Checkout;
using DoJoin.Web.Validators.Common;

namespace DoJoin.Web.Validators.Checkout;

public partial class CheckoutBillingAddressValidator : AbstractValidator<CheckoutBillingAddressModel>
{
    public CheckoutBillingAddressValidator(ILocalizationService localizationService,
        IStateProvinceService stateProvinceService,
        AddressSettings addressSettings,
        CustomerSettings customerSettings)
    {
        RuleFor(billingAddress => billingAddress.BillingNewAddress).SetValidator(new AddressValidator(localizationService, stateProvinceService, addressSettings, customerSettings));
    }
}