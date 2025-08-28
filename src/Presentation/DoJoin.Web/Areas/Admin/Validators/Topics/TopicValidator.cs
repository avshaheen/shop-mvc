using FluentValidation;
using DoJoin.Core.Domain.Topics;
using DoJoin.Services.Localization;
using DoJoin.Services.Seo;
using DoJoin.Web.Areas.Admin.Models.Topics;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Topics;

public partial class TopicValidator : BaseDoJoinValidator<TopicModel>
{
    public TopicValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.SeName)
            .Length(0, DoJoinSeoDefaults.ForumTopicLength)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.SEO.SeName.MaxLengthValidation"), DoJoinSeoDefaults.ForumTopicLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .When(x => x.IsPasswordProtected)
            .WithMessageAwait(localizationService.GetResourceAsync("Validation.Password.IsNotEmpty"));

        SetDatabaseValidationRules<Topic>();
    }
}