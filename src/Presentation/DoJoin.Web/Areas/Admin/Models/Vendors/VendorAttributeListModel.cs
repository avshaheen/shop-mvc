using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor attribute list model
/// </summary>
public partial record VendorAttributeListModel : BasePagedListModel<VendorAttributeModel>
{
}