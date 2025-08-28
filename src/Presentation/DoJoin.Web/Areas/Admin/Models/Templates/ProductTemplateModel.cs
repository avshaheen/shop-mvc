using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Templates;

/// <summary>
/// Represents a product template model
/// </summary>
public partial record ProductTemplateModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.Templates.Product.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Product.ViewPath")]
    public string ViewPath { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Product.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Product.IgnoredProductTypes")]
    public string IgnoredProductTypes { get; set; }

    #endregion
}