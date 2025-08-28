using FluentValidation;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Customers;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Customers;

public partial class CustomerRoleValidator : BaseDoJoinValidator<CustomerRoleModel>
{
    public CustomerRoleValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Customers.CustomerRoles.Fields.Name.Required"));

        SetDatabaseValidationRules<CustomerRole>();
    }
}