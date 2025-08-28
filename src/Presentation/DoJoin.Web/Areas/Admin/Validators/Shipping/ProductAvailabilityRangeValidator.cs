using FluentValidation;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Shipping;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Shipping;

public partial class ProductAvailabilityRangeValidator : BaseDoJoinValidator<ProductAvailabilityRangeModel>
{
    public ProductAvailabilityRangeValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.ProductAvailabilityRanges.Fields.Name.Required"));

        SetDatabaseValidationRules<ProductAvailabilityRange>();
    }
}