using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer activity log list model
/// </summary>
public partial record CustomerActivityLogListModel : BasePagedListModel<CustomerActivityLogModel>
{
}