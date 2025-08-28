using FluentValidation;
using DoJoin.Core.Domain.Vendors;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Vendors;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Vendors;

public partial class VendorAttributeValueValidator : BaseDoJoinValidator<VendorAttributeValueModel>
{
    public VendorAttributeValueValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Vendors.VendorAttributes.Values.Fields.Name.Required"));

        SetDatabaseValidationRules<VendorAttributeValue>();
    }
}