using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a country report model
/// </summary>
public partial record CountryReportModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.Fields.CountryName")]
    public string CountryName { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.Fields.TotalOrders")]
    public int TotalOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.Fields.SumOrders")]
    public string SumOrders { get; set; }

    #endregion
}