using FluentAssertions;
using DoJoin.Core.Domain.Customers;
using DoJoin.Web.Factories;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Public.Factories;

[TestFixture]
public class NewsletterModelFactoryTests : BaseDoJoinTest
{
    private INewsletterModelFactory _newsletterModelFactory;

    [OneTimeSetUp]
    public void SetUp()
    {
        _newsletterModelFactory = GetService<INewsletterModelFactory>();
    }

    [Test]
    public async Task CanPrepareNewsletterBoxModel()
    {
        var model = await _newsletterModelFactory.PrepareNewsletterBoxModelAsync();

        model.AllowToUnsubscribe.Should().Be(GetService<CustomerSettings>().NewsletterBlockAllowToUnsubscribe);
    }

    [Test]
    public async Task CanPrepareSubscriptionActivationModel()
    {
        var activated = (await _newsletterModelFactory.PrepareSubscriptionActivationModelAsync(true)).Result;

        var deactivated = (await _newsletterModelFactory.PrepareSubscriptionActivationModelAsync(false)).Result;

        activated.Should().NotBe(deactivated);
    }
}