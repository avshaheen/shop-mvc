using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a low stock product search model
/// </summary>
public partial record LowStockProductSearchModel : BaseSearchModel
{
    #region Ctor

    public LowStockProductSearchModel()
    {
        AvailablePublishedOptions = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Reports.LowStock.SearchPublished")]
    public int SearchPublishedId { get; set; }
    public IList<SelectListItem> AvailablePublishedOptions { get; set; }

    #endregion
}