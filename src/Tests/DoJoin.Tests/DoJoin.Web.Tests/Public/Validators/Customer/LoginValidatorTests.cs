using FluentValidation.TestHelper;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Localization;
using DoJoin.Web.Models.Customer;
using DoJoin.Web.Validators.Customer;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Public.Validators.Customer;

[TestFixture]
public class LoginValidatorTests : BaseDoJoinTest
{
    private LoginValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new LoginValidator(GetService<ILocalizationService>(), GetService<CustomerSettings>());
    }

    [Test]
    public void ShouldHaveErrorWhenEmailIsNullOrEmpty()
    {
        var model = new LoginModel
        {
            Email = null
        };
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Email);
        model.Email = string.Empty;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Test]
    public void ShouldHaveErrorWhenEmailIsWrongFormat()
    {
        var model = new LoginModel
        {
            Email = "adminexample.com"
        };
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Test]
    public void ShouldNotHaveErrorWhenEmailIsCorrectFormat()
    {
        var model = new LoginModel
        {
            Email = "admin@example.com"
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Test]
    public void ShouldNotHaveErrorWhenEmailIsNullButUsernamesAreEnabled()
    {
        var customerSettings = new CustomerSettings
        {
            UsernamesEnabled = true
        };
        _validator = new LoginValidator(GetService<ILocalizationService>(), customerSettings);

        var model = new LoginModel
        {
            Email = null
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.Email);
    }
}