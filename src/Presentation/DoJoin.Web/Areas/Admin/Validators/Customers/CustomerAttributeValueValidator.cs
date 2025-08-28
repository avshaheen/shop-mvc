using FluentValidation;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Customers;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Customers;

public partial class CustomerAttributeValueValidator : BaseDoJoinValidator<CustomerAttributeValueModel>
{
    public CustomerAttributeValueValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Customers.CustomerAttributes.Values.Fields.Name.Required"));

        SetDatabaseValidationRules<CustomerAttributeValue>();
    }
}