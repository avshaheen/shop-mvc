using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Validators;
using DoJoin.Web.Models.PrivateMessages;

namespace DoJoin.Web.Validators.PrivateMessages;

public partial class SendPrivateMessageValidator : BaseDoJoinValidator<SendPrivateMessageModel>
{
    public SendPrivateMessageValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("PrivateMessages.SubjectCannotBeEmpty"));
        RuleFor(x => x.Message).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("PrivateMessages.MessageCannotBeEmpty"));
    }
}