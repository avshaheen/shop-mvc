using FluentValidation;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Discounts;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Discounts;

public partial class DiscountValidator : BaseDoJoinValidator<DiscountModel>
{
    public DiscountValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Promotions.Discounts.Fields.Name.Required"));

        SetDatabaseValidationRules<Discount>();
    }
}