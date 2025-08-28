using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Templates;

/// <summary>
/// Represents a manufacturer template model
/// </summary>
public partial record ManufacturerTemplateModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.Templates.Manufacturer.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Manufacturer.ViewPath")]
    public string ViewPath { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Manufacturer.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}