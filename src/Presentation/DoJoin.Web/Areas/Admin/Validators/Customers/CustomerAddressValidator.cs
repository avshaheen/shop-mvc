using FluentValidation;
using DoJoin.Core.Domain.Common;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Customers;
using DoJoin.Web.Areas.Admin.Validators.Common;

namespace DoJoin.Web.Areas.Admin.Validators.Customers;

public partial class CustomerAddressValidator : AbstractValidator<CustomerAddressModel>
{
    public CustomerAddressValidator(ILocalizationService localizationService,
        AddressSettings addressSettings)
    {
        RuleFor(model => model.Address).SetValidator(new AddressValidator(addressSettings, localizationService));
    }
}