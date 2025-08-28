using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer address list model
/// </summary>
public partial record CustomerAddressListModel : BasePagedListModel<AddressModel>
{
}