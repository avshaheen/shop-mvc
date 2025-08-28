using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Templates;

/// <summary>
/// Represents a category template model
/// </summary>
public partial record CategoryTemplateModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.Templates.Category.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Category.ViewPath")]
    public string ViewPath { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Category.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}