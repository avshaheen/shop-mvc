using FluentValidation;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Templates;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Templates;

public partial class ManufacturerTemplateValidator : BaseDoJoinValidator<ManufacturerTemplateModel>
{
    public ManufacturerTemplateValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.Templates.Manufacturer.Name.Required"));
        RuleFor(x => x.ViewPath).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.Templates.Manufacturer.ViewPath.Required"));

        SetDatabaseValidationRules<ManufacturerTemplate>();
    }
}