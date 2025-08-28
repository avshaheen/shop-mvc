using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents an incomplete order report model
/// </summary>
public partial record OrderIncompleteReportModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.SalesReport.Incomplete.Item")]
    public string Item { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Incomplete.Total")]
    public string Total { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Incomplete.Count")]
    public int Count { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Incomplete.View")]
    public string ViewLink { get; set; }

    #endregion
}