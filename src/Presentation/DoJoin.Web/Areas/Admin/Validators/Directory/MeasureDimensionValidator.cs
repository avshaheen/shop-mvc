using FluentValidation;
using DoJoin.Core.Domain.Directory;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Directory;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Directory;

public partial class MeasureDimensionValidator : BaseDoJoinValidator<MeasureDimensionModel>
{
    public MeasureDimensionValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.Measures.Dimensions.Fields.Name.Required"));
        RuleFor(x => x.SystemKeyword).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.Measures.Dimensions.Fields.SystemKeyword.Required"));

        SetDatabaseValidationRules<MeasureDimension>();
    }
}