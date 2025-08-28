using FluentValidation;
using DoJoin.Core.Domain.Polls;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Polls;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Polls;

public partial class PollValidator : BaseDoJoinValidator<PollModel>
{
    public PollValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Polls.Fields.Name.Required"));

        SetDatabaseValidationRules<Poll>();
    }
}