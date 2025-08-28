using FluentValidation;
using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Forums;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Forums;

public partial class ForumGroupValidator : BaseDoJoinValidator<ForumGroupModel>
{
    public ForumGroupValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Forums.ForumGroup.Fields.Name.Required"));

        SetDatabaseValidationRules<ForumGroup>();
    }
}