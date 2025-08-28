using FluentValidation;
using DoJoin.Core.Domain.News;
using DoJoin.Services.Localization;
using DoJoin.Services.Seo;
using DoJoin.Web.Areas.Admin.Models.News;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.News;

public partial class NewsItemValidator : BaseDoJoinValidator<NewsItemModel>
{
    public NewsItemValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Title).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.News.NewsItems.Fields.Title.Required"));

        RuleFor(x => x.Short).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.News.NewsItems.Fields.Short.Required"));

        RuleFor(x => x.Full).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.News.NewsItems.Fields.Full.Required"));

        RuleFor(x => x.SeName).Length(0, DoJoinSeoDefaults.SearchEngineNameLength)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.SEO.SeName.MaxLengthValidation"), DoJoinSeoDefaults.SearchEngineNameLength);

        SetDatabaseValidationRules<NewsItem>();
    }
}