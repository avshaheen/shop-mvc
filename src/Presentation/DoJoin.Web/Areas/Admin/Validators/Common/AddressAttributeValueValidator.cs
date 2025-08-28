using FluentValidation;
using DoJoin.Core.Domain.Common;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Common;

public partial class AddressAttributeValueValidator : BaseDoJoinValidator<AddressAttributeValueModel>
{
    public AddressAttributeValueValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.AddressAttributes.Values.Fields.Name.Required"));

        SetDatabaseValidationRules<AddressAttributeValue>();
    }
}