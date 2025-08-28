using FluentValidation;
using DoJoin.Core.Domain.Configuration;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Settings;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Settings;

public partial class SettingValidator : BaseDoJoinValidator<SettingModel>
{
    public SettingValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Settings.AllSettings.Fields.Name.Required"));

        SetDatabaseValidationRules<Setting>();
    }
}