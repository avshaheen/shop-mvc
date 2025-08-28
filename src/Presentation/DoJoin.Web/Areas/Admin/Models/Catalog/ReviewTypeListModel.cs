using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a review type list model
/// </summary>
public partial record ReviewTypeListModel : BasePagedListModel<ReviewTypeModel>
{
}