using FluentValidation;
using DoJoin.Core.Domain.Blogs;
using DoJoin.Services.Localization;
using DoJoin.Services.Seo;
using DoJoin.Web.Areas.Admin.Models.Blogs;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Blogs;

public partial class BlogPostValidator : BaseDoJoinValidator<BlogPostModel>
{
    public BlogPostValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Blog.BlogPosts.Fields.Title.Required"));

        RuleFor(x => x.Body)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Blog.BlogPosts.Fields.Body.Required"));

        //blog tags should not contain dots
        //current implementation does not support it because it can be handled as file extension
        RuleFor(x => x.Tags)
            .Must(x => x == null || !x.Contains('.'))
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Blog.BlogPosts.Fields.Tags.NoDots"));

        RuleFor(x => x.SeName).Length(0, DoJoinSeoDefaults.SearchEngineNameLength)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.SEO.SeName.MaxLengthValidation"), DoJoinSeoDefaults.SearchEngineNameLength);

        SetDatabaseValidationRules<BlogPost>();
    }
}