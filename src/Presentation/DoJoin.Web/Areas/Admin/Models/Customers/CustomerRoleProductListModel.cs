using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer role product list model
/// </summary>
public partial record CustomerRoleProductListModel : BasePagedListModel<ProductModel>
{
}