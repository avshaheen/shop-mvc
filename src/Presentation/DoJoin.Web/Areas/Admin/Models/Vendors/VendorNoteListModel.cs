using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor note list model
/// </summary>
public partial record VendorNoteListModel : BasePagedListModel<VendorNoteModel>
{
}