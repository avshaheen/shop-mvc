using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Validators;
using DoJoin.Web.Models.Boards;

namespace DoJoin.Web.Validators.Boards;

public partial class EditForumPostValidator : BaseDoJoinValidator<EditForumPostModel>
{
    public EditForumPostValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Text).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Forum.TextCannotBeEmpty"));
    }
}