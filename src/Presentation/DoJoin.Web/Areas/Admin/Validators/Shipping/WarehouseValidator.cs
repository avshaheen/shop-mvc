using FluentValidation;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Shipping;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Shipping;

public partial class WarehouseValidator : BaseDoJoinValidator<WarehouseModel>
{
    public WarehouseValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.Warehouses.Fields.Name.Required"));

        SetDatabaseValidationRules<Warehouse>();
    }
}