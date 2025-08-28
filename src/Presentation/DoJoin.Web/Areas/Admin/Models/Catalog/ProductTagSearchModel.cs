using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product tag search model
/// </summary>
public partial record ProductTagSearchModel : BaseSearchModel
{
    [DoJoinResourceDisplayName("Admin.Catalog.ProductTags.Fields.SearchTagName")]
    public string SearchTagName { get; set; }
}