using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a discount manufacturer model
/// </summary>
public partial record DiscountManufacturerModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ManufacturerId { get; set; }

    public string ManufacturerName { get; set; }

    #endregion
}