using FluentValidation;
using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Messages;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Messages;

public partial class NewsLetterSubscriptionValidator : BaseDoJoinValidator<NewsletterSubscriptionModel>
{
    public NewsLetterSubscriptionValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Email).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Promotions.NewsLetterSubscriptions.Fields.Email.Required"));
        RuleFor(x => x.Email)
            .IsEmailAddress()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"));

        SetDatabaseValidationRules<NewsLetterSubscription>();
    }
}