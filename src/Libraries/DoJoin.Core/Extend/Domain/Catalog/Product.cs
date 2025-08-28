using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Core.Domain.Localization;
using DoJoin.Core.Domain.Security;
using DoJoin.Core.Domain.Seo;
using DoJoin.Core.Domain.Stores;

namespace DoJoin.Core.Domain.Catalog;

/// <summary>
/// Represents a product
/// </summary>
public partial class Product : BaseEntity, ILocalizedEntity, ISlugSupported, IAclSupported, IStoreMappingSupported, IDiscountSupported<DiscountProductMapping>, ISoftDeletedEntity
{
    //reserved Quantity  just for one product
    public int ReservedQuantity { get; set; }
    //Add SpecialPrice
    public decimal? SpecialPrice { get; set; }
    //Add SpecialPriceStartDateTimeUtc
    public DateTime? SpecialPriceStartDateTimeUtc { get; set; }
    //Add SpecialPriceEndDateTimeUtc
    public DateTime? SpecialPriceEndDateTimeUtc { get; set; }
}