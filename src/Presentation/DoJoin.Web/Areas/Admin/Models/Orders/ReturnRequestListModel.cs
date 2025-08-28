using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a return request list model
/// </summary>
public partial record ReturnRequestListModel : BasePagedListModel<ReturnRequestModel>
{
}