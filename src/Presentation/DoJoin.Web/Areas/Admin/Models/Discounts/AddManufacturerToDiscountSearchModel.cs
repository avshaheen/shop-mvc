using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a manufacturer search model to add to the discount
/// </summary>
public partial record AddManufacturerToDiscountSearchModel : BaseSearchModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Manufacturers.List.SearchManufacturerName")]
    public string SearchManufacturerName { get; set; }

    #endregion
}