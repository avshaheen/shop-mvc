using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product picture model
/// </summary>
public partial record ProductPictureModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ProductId { get; set; }

    [UIHint("MultiPicture")]
    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Pictures.Fields.Picture")]
    public int PictureId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Pictures.Fields.Picture")]
    public string PictureUrl { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Pictures.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Pictures.Fields.OverrideAltAttribute")]
    public string OverrideAltAttribute { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Multimedia.Pictures.Fields.OverrideTitleAttribute")]
    public string OverrideTitleAttribute { get; set; }

    #endregion
}