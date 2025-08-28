using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer attribute list model
/// </summary>
public partial record CustomerAttributeListModel : BasePagedListModel<CustomerAttributeModel>
{
}