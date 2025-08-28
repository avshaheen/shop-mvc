using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor list model
/// </summary>
public partial record VendorListModel : BasePagedListModel<VendorModel>
{
}