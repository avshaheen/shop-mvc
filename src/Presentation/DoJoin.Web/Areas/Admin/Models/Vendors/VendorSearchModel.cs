using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor search model
/// </summary>
public partial record VendorSearchModel : BaseSearchModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Vendors.List.SearchName")]
    public string SearchName { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.List.SearchEmail")]
    public string SearchEmail { get; set; }

    #endregion
}