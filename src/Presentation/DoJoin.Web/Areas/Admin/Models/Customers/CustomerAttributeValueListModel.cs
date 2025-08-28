using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer attribute value list model
/// </summary>
public partial record CustomerAttributeValueListModel : BasePagedListModel<CustomerAttributeValueModel>
{
}