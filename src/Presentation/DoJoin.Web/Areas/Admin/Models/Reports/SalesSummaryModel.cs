using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a sales summary model
/// </summary>
public partial record SalesSummaryModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Reports.SalesSummary.Fields.Summary")]
    public string Summary { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.SalesSummary.Fields.NumberOfOrders")]
    public int NumberOfOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.SalesSummary.Fields.Profit")]
    public string ProfitStr { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.SalesSummary.Fields.Shipping")]
    public string Shipping { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.SalesSummary.Fields.Tax")]
    public string Tax { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.SalesSummary.Fields.OrderTotal")]
    public string OrderTotal { get; set; }

    #endregion
}