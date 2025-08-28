using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a never sold products report search model
/// </summary>
public partial record NeverSoldReportSearchModel : BaseSearchModel
{
    #region Ctor

    public NeverSoldReportSearchModel()
    {
        AvailableCategories = new List<SelectListItem>();
        AvailableManufacturers = new List<SelectListItem>();
        AvailableStores = new List<SelectListItem>();
        AvailableVendors = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.StartDate")]
    [UIHint("DateNullable")]
    public DateTime? StartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.EndDate")]
    [UIHint("DateNullable")]
    public DateTime? EndDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.SearchCategory")]
    public int SearchCategoryId { get; set; }

    public IList<SelectListItem> AvailableCategories { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.SearchManufacturer")]
    public int SearchManufacturerId { get; set; }

    public IList<SelectListItem> AvailableManufacturers { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.SearchStore")]
    public int SearchStoreId { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    [DoJoinResourceDisplayName("Admin.Reports.Sales.NeverSold.SearchVendor")]
    public int SearchVendorId { get; set; }

    public IList<SelectListItem> AvailableVendors { get; set; }

    public bool IsLoggedInAsVendor { get; set; }

    #endregion
}