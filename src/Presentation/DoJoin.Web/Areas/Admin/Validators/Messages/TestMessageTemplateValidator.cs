using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Messages;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Messages;

public partial class TestMessageTemplateValidator : BaseDoJoinValidator<TestMessageTemplateModel>
{
    public TestMessageTemplateValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.SendTo).NotEmpty();
        RuleFor(x => x.SendTo)
            .IsEmailAddress()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"));
    }
}