using FluentValidation;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Localization;
using DoJoin.Services.Seo;
using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Catalog;

public partial class ProductValidator : BaseDoJoinValidator<ProductModel>
{
    public ProductValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.Name.Required"));

        RuleFor(x => x.SeName)
            .Length(0, DoJoinSeoDefaults.SearchEngineNameLength)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.SEO.SeName.MaxLengthValidation"), DoJoinSeoDefaults.SearchEngineNameLength);

        RuleFor(x => x.RentalPriceLength)
            .GreaterThan(0)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.RentalPriceLength.ShouldBeGreaterThanZero"))
            .When(x => x.IsRental);

        SetDatabaseValidationRules<Product>();
    }
}