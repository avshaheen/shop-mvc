using FluentValidation;
using DoJoin.Core;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Catalog;

public partial class ProductReviewValidator : BaseDoJoinValidator<ProductReviewModel>
{
    public ProductReviewValidator(ILocalizationService localizationService, IWorkContext workContext)
    {
        var isLoggedInAsVendor = workContext.GetCurrentVendorAsync().Result != null;
        //vendor can edit "Reply text" only
        if (!isLoggedInAsVendor)
        {
            RuleFor(x => x.Title).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.ProductReviews.Fields.Title.Required"));
            RuleFor(x => x.ReviewText).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.ProductReviews.Fields.ReviewText.Required"));
        }

        SetDatabaseValidationRules<ProductReview>();
    }
}