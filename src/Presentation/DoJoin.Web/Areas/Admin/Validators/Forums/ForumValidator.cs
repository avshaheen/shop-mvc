using FluentValidation;
using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Forums;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Forums;

public partial class ForumValidator : BaseDoJoinValidator<ForumModel>
{
    public ForumValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Forums.Forum.Fields.Name.Required"));
        RuleFor(x => x.ForumGroupId).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Forums.Forum.Fields.ForumGroupId.Required"));

        SetDatabaseValidationRules<Forum>();
    }
}