using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Affiliates;

/// <summary>
/// Represents an affiliated order list model
/// </summary>
public partial record AffiliatedOrderListModel : BasePagedListModel<AffiliatedOrderModel>
{
}