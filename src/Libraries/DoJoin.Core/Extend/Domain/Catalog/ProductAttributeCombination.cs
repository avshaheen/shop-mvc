namespace DoJoin.Core.Domain.Catalog;

/// <summary>
/// Represents a product attribute combination
/// </summary>
public partial class ProductAttributeCombination : BaseEntity
{
    /// <summary>
    /// Gets or sets the quantity of reserved products
    /// </summary>
    public int ReservedQuantity { get; set; }
}