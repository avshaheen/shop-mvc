using FluentValidation;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Validators;
using DoJoin.Web.Models.Customer;

namespace DoJoin.Web.Validators.Customer;

public partial class GiftCardValidator : BaseDoJoinValidator<CheckGiftCardBalanceModel>
{
    public GiftCardValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.GiftCardCode).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("CheckGiftCardBalance.GiftCardCouponCode.Empty"));
    }
}