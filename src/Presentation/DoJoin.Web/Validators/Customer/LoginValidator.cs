using FluentValidation;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Validators;
using DoJoin.Web.Models.Customer;

namespace DoJoin.Web.Validators.Customer;

public partial class LoginValidator : BaseDoJoinValidator<LoginModel>
{
    public LoginValidator(ILocalizationService localizationService, CustomerSettings customerSettings)
    {
        if (!customerSettings.UsernamesEnabled)
        {
            //login by email
            RuleFor(x => x.Email).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Account.Login.Fields.Email.Required"));
            RuleFor(x => x.Email)
                .IsEmailAddress()
                .WithMessageAwait(localizationService.GetResourceAsync("Common.WrongEmail"));
        }
    }
}