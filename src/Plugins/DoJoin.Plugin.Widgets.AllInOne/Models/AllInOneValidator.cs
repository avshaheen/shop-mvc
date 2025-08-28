using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Plugin.Widgets.AllInOne.Models
{
    public partial class AllInOneValidator : BaseDoJoinValidator<AllInOneModel>
    {
        public AllInOneValidator(ILocalizationService localizationService)
        {
            RuleFor(x => x.Name)
                .NotNull()
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.AllInOne.Fields.Name.Required"));

            RuleFor(x => x.SystemWidgetZone)
                .NotNull()
                .When(x => string.IsNullOrEmpty(x.SystemWidgetZone))
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.Widgets.AllInOne.ErrorMessages.SystemWidgetZoneCannotBeEmpty"));     

        }
    }
}