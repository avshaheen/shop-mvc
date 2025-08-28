using FluentValidation;
using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Messages;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Messages;

public partial class EmailAccountValidator : BaseDoJoinValidator<EmailAccountModel>
{
    public EmailAccountValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Email).NotEmpty();
        RuleFor(x => x.Email)
            .IsEmailAddress()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"));

        RuleFor(x => x.DisplayName).NotEmpty();
        RuleFor(x => x.MaxNumberOfEmails).NotEmpty().GreaterThan(0)
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.EmailAccounts.Fields.MaxNumberOfEmails.ShouldBeGreaterThanZero"));

        RuleFor(x => x.ClientId)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.EmailAccounts.Fields.ClientId.Required"))
            .When(x => x.EmailAuthenticationMethod == EmailAuthenticationMethod.GmailOAuth2 || x.EmailAuthenticationMethod == EmailAuthenticationMethod.MicrosoftOAuth2);

        RuleFor(x => x.TenantId)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.EmailAccounts.Fields.TenantId.Required"))
            .When(x => x.EmailAuthenticationMethod == EmailAuthenticationMethod.MicrosoftOAuth2);

        SetDatabaseValidationRules<EmailAccount>();
    }
}