using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a registered customers report model
/// </summary>
public partial record RegisteredCustomersReportModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Reports.Customers.RegisteredCustomers.Fields.Period")]
    public string Period { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Customers.RegisteredCustomers.Fields.Customers")]
    public int Customers { get; set; }

    #endregion
}