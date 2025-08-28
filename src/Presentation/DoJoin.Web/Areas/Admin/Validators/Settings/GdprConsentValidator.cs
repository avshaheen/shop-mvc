using FluentValidation;
using DoJoin.Core.Domain.Gdpr;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Settings;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Settings;

public partial class GdprConsentValidator : BaseDoJoinValidator<GdprConsentModel>
{
    public GdprConsentValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Message).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Settings.Gdpr.Consent.Message.Required"));
        RuleFor(x => x.RequiredMessage)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Settings.Gdpr.Consent.RequiredMessage.Required"))
            .When(x => x.IsRequired);

        SetDatabaseValidationRules<GdprConsent>();
    }
}