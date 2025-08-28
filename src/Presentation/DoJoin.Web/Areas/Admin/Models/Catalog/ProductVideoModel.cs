using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product video model
/// </summary>
public partial record ProductVideoModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Videos.Fields.VideoUrl")]
    public string VideoUrl { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Videos.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}