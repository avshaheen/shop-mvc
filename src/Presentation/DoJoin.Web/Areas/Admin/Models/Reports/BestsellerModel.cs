using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a bestseller model
/// </summary>
public partial record BestsellerModel : BaseDoJoinModel
{
    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Bestsellers.Fields.Name")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Bestsellers.Fields.TotalAmount")]
    public string TotalAmount { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Bestsellers.Fields.TotalQuantity")]
    public decimal TotalQuantity { get; set; }

    #endregion
}