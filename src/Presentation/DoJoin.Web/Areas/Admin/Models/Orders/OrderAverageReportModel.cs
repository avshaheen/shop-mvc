using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents an order average report line summary model
/// </summary>
public partial record OrderAverageReportModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.SalesReport.Average.OrderStatus")]
    public string OrderStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Average.SumTodayOrders")]
    public string SumTodayOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Average.SumThisWeekOrders")]
    public string SumThisWeekOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Average.SumThisMonthOrders")]
    public string SumThisMonthOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Average.SumThisYearOrders")]
    public string SumThisYearOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.SalesReport.Average.SumAllTimeOrders")]
    public string SumAllTimeOrders { get; set; }

    #endregion
}