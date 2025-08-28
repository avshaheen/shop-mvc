using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a never sold products report model
/// </summary>
public partial record NeverSoldReportModel : BaseDoJoinModel
{
    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.Fields.Name")]
    public string ProductName { get; set; }

    #endregion
}