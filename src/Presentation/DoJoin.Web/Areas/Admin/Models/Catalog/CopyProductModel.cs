using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a copy product model
/// </summary>
public partial record CopyProductModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Copy.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Copy.CopyMultimedia")]
    public bool CopyMultimedia { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Copy.Published")]
    public bool Published { get; set; }

    #endregion
}