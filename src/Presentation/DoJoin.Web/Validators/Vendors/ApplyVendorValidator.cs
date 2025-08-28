using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Validators;
using DoJoin.Web.Models.Vendors;

namespace DoJoin.Web.Validators.Vendors;

public partial class ApplyVendorValidator : BaseDoJoinValidator<ApplyVendorModel>
{
    public ApplyVendorValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Vendors.ApplyAccount.Name.Required"));

        RuleFor(x => x.Email).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Vendors.ApplyAccount.Email.Required"));
        RuleFor(x => x.Email)
            .IsEmailAddress()
            .WithMessageAwait(localizationService.GetResourceAsync("Common.WrongEmail"));
    }
}