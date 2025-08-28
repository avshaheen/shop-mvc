using FluentValidation;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Catalog;

/// <summary>
/// Represents a validator for <see cref="SpecificationAttributeGroupModel"/>
/// </summary>
public partial class SpecificationAttributeGroupValidator : BaseDoJoinValidator<SpecificationAttributeGroupModel>
{
    public SpecificationAttributeGroupValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.Name.Required"));

        SetDatabaseValidationRules<SpecificationAttributeGroup>();
    }
}