using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a best customers report model
/// </summary>
public partial record BestCustomersReportModel : BaseDoJoinModel
{
    #region Properties

    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.Customer")]
    public string CustomerName { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.OrderTotal")]
    public string OrderTotal { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.OrderCount")]
    public decimal OrderCount { get; set; }

    #endregion
}