using FluentValidation;
using DoJoin.Core.Domain.Localization;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Localization;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Localization;

public partial class LanguageResourceValidator : BaseDoJoinValidator<LocaleResourceModel>
{
    public LanguageResourceValidator(ILocalizationService localizationService)
    {
        //if validation without this set rule is applied, in this case nothing will be validated
        //it's used to prevent auto-validation of child models
        RuleSet(DoJoinValidationDefaults.ValidationRuleSet, () =>
        {
            RuleFor(model => model.ResourceName)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Languages.Resources.Fields.Name.Required"));

            RuleFor(model => model.ResourceValue)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Languages.Resources.Fields.Value.Required"));

            SetDatabaseValidationRules<LocaleStringResource>();
        });
    }
}