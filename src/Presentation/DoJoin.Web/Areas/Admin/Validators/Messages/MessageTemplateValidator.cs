using FluentValidation;
using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Messages;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Messages;

public partial class MessageTemplateValidator : BaseDoJoinValidator<MessageTemplateModel>
{
    public MessageTemplateValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Subject).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.MessageTemplates.Fields.Subject.Required"));
        RuleFor(x => x.Body).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.ContentManagement.MessageTemplates.Fields.Body.Required"));

        SetDatabaseValidationRules<MessageTemplate>();
    }
}