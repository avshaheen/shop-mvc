using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Stores;

/// <summary>
/// Represents a store list model
/// </summary>
public partial record StoreListModel : BasePagedListModel<StoreModel>
{
}