using DoJoin.Core.Domain.Localization;
using DoJoin.Core.Domain.Seo;

namespace DoJoin.Core.Domain.Catalog;

/// <summary>
/// Represents a product tag
/// </summary>
public partial class ProductTag : BaseEntity, ILocalizedEntity, ISlugSupported
{
    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; }
}