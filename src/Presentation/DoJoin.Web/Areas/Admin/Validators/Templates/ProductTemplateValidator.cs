using FluentValidation;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Templates;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Templates;

public partial class ProductTemplateValidator : BaseDoJoinValidator<ProductTemplateModel>
{
    public ProductTemplateValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.Templates.Product.Name.Required"));
        RuleFor(x => x.ViewPath).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.Templates.Product.ViewPath.Required"));

        SetDatabaseValidationRules<ProductTemplate>();
    }
}