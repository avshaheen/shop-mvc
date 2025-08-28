using FluentValidation.TestHelper;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Vendors;
using DoJoin.Web.Areas.Admin.Validators.Vendors;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Admin.Validators.Vendors;

[TestFixture]
public class VendorValidatorTests : BaseDoJoinTest
{
    private VendorValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new VendorValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenPageSizeOptionsHasDuplicateItems()
    {
        var model = new VendorModel
        {
            PageSizeOptions = "1, 2, 3, 5, 2"
        };
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.PageSizeOptions);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPageSizeOptionsHasNotDuplicateItems()
    {
        var model = new VendorModel
        {
            PageSizeOptions = "1, 2, 3, 5, 9"
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PageSizeOptions);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPageSizeOptionsIsNullOrEmpty()
    {
        var model = new VendorModel
        {
            PageSizeOptions = null
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PageSizeOptions);
        model.PageSizeOptions = string.Empty;
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PageSizeOptions);
    }
}