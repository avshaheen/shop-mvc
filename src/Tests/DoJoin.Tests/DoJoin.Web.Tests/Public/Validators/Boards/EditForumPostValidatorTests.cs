using FluentValidation.TestHelper;
using DoJoin.Services.Localization;
using DoJoin.Web.Models.Boards;
using DoJoin.Web.Validators.Boards;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Public.Validators.Boards;

[TestFixture]
public class EditForumPostValidatorTests : BaseDoJoinTest
{
    private EditForumPostValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new EditForumPostValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenTextIsNullOrEmpty()
    {
        var model = new EditForumPostModel
        {
            Text = null
        };
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Text);
        model.Text = string.Empty;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Text);
    }

    [Test]
    public void ShouldNotHaveErrorWhenTextIsSpecified()
    {
        var model = new EditForumPostModel
        {
            Text = "some comment"
        };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.Text);
    }
}