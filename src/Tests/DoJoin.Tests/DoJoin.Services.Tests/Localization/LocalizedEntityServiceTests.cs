using System.Globalization;
using FluentAssertions;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Catalog;
using DoJoin.Services.Localization;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Services.Tests.Localization;

[TestFixture]
public class LocalizedEntityServiceTests : BaseDoJoinTest
{
    private ILocalizedEntityService _localizedEntityService;

    [OneTimeSetUp]
    public void SetUp()
    {
        _localizedEntityService = GetService<ILocalizedEntityService>();
    }

    [Test]
    public async Task CanSaveLocalizedValueAsync()
    {
        var product = await GetService<IProductService>().GetProductByIdAsync(1);

        await _localizedEntityService.SaveLocalizedValueAsync(product, p => p.Name, "test lang 1", 1);
        await _localizedEntityService.SaveLocalizedValueAsync(product, p => p.BasepriceAmount, 1.0M, 1);

        var name = await _localizedEntityService.GetLocalizedValueAsync(1, 1, nameof(Product),
            nameof(Product.Name));

        name.Should().Be("test lang 1");

        var basePriceAmount = await _localizedEntityService.GetLocalizedValueAsync(1, 1, nameof(Product),
            nameof(Product.BasepriceAmount));

        decimal.Parse(basePriceAmount, CultureInfo.InvariantCulture).Should().Be(1M);

        basePriceAmount = await _localizedEntityService.GetLocalizedValueAsync(2, 1, nameof(Product),
            nameof(Product.BasepriceAmount));

        basePriceAmount.Should().BeNullOrEmpty();
    }
}