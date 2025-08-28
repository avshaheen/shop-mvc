using FluentValidation.TestHelper;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Areas.Admin.Validators.Catalog;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Admin.Validators.Catalog;

[TestFixture]
public class ManufacturerValidatorTests : BaseDoJoinTest
{
    private ManufacturerValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new ManufacturerValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenPageSizeOptionsHasDuplicateItems()
    {
        var model = new ManufacturerModel
        {
            PageSizeOptions = "1, 2, 3, 5, 2"
        };
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.PageSizeOptions);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPageSizeOptionsHasNotDuplicateItems()
    {
        var model = new ManufacturerModel
        {
            PageSizeOptions = "1, 2, 3, 5, 9"
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PageSizeOptions);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPageSizeOptionsIsNullOrEmpty()
    {
        var model = new ManufacturerModel
        {
            PageSizeOptions = null
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PageSizeOptions);
        model.PageSizeOptions = string.Empty;
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.PageSizeOptions);
    }
}