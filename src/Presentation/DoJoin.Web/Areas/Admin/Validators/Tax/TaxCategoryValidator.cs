using FluentValidation;
using DoJoin.Core.Domain.Tax;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Tax;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Tax;

public partial class TaxCategoryValidator : BaseDoJoinValidator<TaxCategoryModel>
{
    public TaxCategoryValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Tax.Categories.Fields.Name.Required"));

        SetDatabaseValidationRules<TaxCategory>();
    }
}