using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product review list model
/// </summary>
public partial record ProductReviewListModel : BasePagedListModel<ProductReviewModel>
{
}