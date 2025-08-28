using FluentValidation;
using DoJoin.Core.Domain.Polls;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Polls;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Polls;

public partial class PollAnswerValidator : BaseDoJoinValidator<PollAnswerModel>
{
    public PollAnswerValidator(ILocalizationService localizationService)
    {
        //if validation without this set rule is applied, in this case nothing will be validated
        //it's used to prevent auto-validation of child models
        RuleSet(DoJoinValidationDefaults.ValidationRuleSet, () =>
        {
            RuleFor(model => model.Name)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.Polls.Answers.Fields.Name.Required"));

            SetDatabaseValidationRules<PollAnswer>();
        });
    }
}