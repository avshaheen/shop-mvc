using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Plugins;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Plugins;

public partial class PluginValidator : BaseDoJoinValidator<PluginModel>
{
    public PluginValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.FriendlyName).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Plugins.Fields.FriendlyName.Required"));
    }
}