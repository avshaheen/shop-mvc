using FluentValidation;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Localization;
using DoJoin.Web.Models.Customer;
using DoJoin.Web.Validators.Common;

namespace DoJoin.Web.Validators.Customer;

public partial class CustomerAddressEditValidator : AbstractValidator<CustomerAddressEditModel>
{
    public CustomerAddressEditValidator(ILocalizationService localizationService,
        IStateProvinceService stateProvinceService,
        AddressSettings addressSettings,
        CustomerSettings customerSettings)
    {
        RuleFor(model => model.Address).SetValidator(new AddressValidator(localizationService, stateProvinceService, addressSettings, customerSettings));
    }
}