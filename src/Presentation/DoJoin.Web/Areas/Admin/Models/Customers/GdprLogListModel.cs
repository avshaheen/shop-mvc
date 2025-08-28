using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a GDPR request list model
/// </summary>
public partial record GdprLogListModel : BasePagedListModel<GdprLogModel>
{
}