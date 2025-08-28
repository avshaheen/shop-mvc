using FluentValidation;
using DoJoin.Core.Domain.Directory;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Directory;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Directory;

public partial class CountryValidator : BaseDoJoinValidator<CountryModel>
{
    public CountryValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Countries.Fields.Name.Required"));
        RuleFor(p => p.Name).Length(1, 100);

        RuleFor(x => x.TwoLetterIsoCode)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Countries.Fields.TwoLetterIsoCode.Required"));
        RuleFor(x => x.TwoLetterIsoCode)
            .Length(2)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Countries.Fields.TwoLetterIsoCode.Length"));

        RuleFor(x => x.ThreeLetterIsoCode)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Countries.Fields.ThreeLetterIsoCode.Required"));
        RuleFor(x => x.ThreeLetterIsoCode)
            .Length(3)
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Countries.Fields.ThreeLetterIsoCode.Length"));

        SetDatabaseValidationRules<Country>();
    }
}