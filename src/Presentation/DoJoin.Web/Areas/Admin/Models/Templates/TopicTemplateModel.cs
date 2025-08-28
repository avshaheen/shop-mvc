using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Templates;

/// <summary>
/// Represents a topic template model
/// </summary>
public partial record TopicTemplateModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.Templates.Topic.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Topic.ViewPath")]
    public string ViewPath { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Templates.Topic.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}