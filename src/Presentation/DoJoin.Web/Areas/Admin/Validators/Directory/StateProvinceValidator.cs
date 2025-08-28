using FluentValidation;
using DoJoin.Core.Domain.Directory;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Directory;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Directory;

public partial class StateProvinceValidator : BaseDoJoinValidator<StateProvinceModel>
{
    public StateProvinceValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Countries.States.Fields.Name.Required"));

        SetDatabaseValidationRules<StateProvince>();
    }
}