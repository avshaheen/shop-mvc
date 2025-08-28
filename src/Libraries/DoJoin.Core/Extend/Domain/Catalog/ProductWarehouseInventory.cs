namespace DoJoin.Core.Domain.Catalog;

/// <summary>
/// Represents a record to manage product inventory per warehouse
/// </summary>
public partial class ProductWarehouseInventory : BaseEntity
{
    /// <summary>
    /// Gets or sets the product attributeCombination id
    /// </summary>
    public int? ProductAttributeCombinationId { get; set; }
}