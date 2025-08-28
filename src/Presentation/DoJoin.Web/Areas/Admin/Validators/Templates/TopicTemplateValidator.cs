using FluentValidation;
using DoJoin.Core.Domain.Topics;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Templates;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Templates;

public partial class TopicTemplateValidator : BaseDoJoinValidator<TopicTemplateModel>
{
    public TopicTemplateValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.Templates.Topic.Name.Required"));
        RuleFor(x => x.ViewPath).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.Templates.Topic.ViewPath.Required"));

        SetDatabaseValidationRules<TopicTemplate>();
    }
}