using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a manufacturer list model to add to the discount
/// </summary>
public partial record AddManufacturerToDiscountListModel : BasePagedListModel<ManufacturerModel>
{
}