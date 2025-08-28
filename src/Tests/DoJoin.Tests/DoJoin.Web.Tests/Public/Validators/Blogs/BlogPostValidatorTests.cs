using FluentValidation.TestHelper;
using DoJoin.Services.Localization;
using DoJoin.Web.Models.Blogs;
using DoJoin.Web.Validators.Blogs;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Public.Validators.Blogs;

[TestFixture]
public class BlogPostValidatorTests : BaseDoJoinTest
{
    private BlogPostValidator _validator;

    [OneTimeSetUp]
    public void Setup()
    {
        _validator = new BlogPostValidator(GetService<ILocalizationService>());
    }

    [Test]
    public void ShouldHaveErrorWhenCommentIsNullOrEmpty()
    {
        var model = new BlogPostModel { AddNewComment = { CommentText = null } };
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.AddNewComment.CommentText);
        model.AddNewComment.CommentText = string.Empty;
        _validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.AddNewComment.CommentText);
    }

    [Test]
    public void ShouldNotHaveErrorWhenCommentIsSpecified()
    {
        var model = new BlogPostModel { AddNewComment = { CommentText = "some comment" } };
        _validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.AddNewComment.CommentText);
    }
}