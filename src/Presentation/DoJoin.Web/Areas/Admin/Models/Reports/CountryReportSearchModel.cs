using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a country report search model
/// </summary>
public partial record CountryReportSearchModel : BaseSearchModel
{
    #region Ctor

    public CountryReportSearchModel()
    {
        AvailableOrderStatuses = new List<SelectListItem>();
        AvailablePaymentStatuses = new List<SelectListItem>();
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.StartDate")]
    [UIHint("DateNullable")]
    public DateTime? StartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.EndDate")]
    [UIHint("DateNullable")]
    public DateTime? EndDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.OrderStatus")]
    public int OrderStatusId { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.PaymentStatus")]
    public int PaymentStatusId { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.Country.SearchStore")]
    public int SearchStoreId { get; set; }

    public IList<SelectListItem> AvailableOrderStatuses { get; set; }

    public IList<SelectListItem> AvailablePaymentStatuses { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    #endregion
}