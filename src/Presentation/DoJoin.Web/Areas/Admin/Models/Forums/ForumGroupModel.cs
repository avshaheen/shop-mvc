using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Forums;

/// <summary>
/// Represents a forum group model
/// </summary>
public partial record ForumGroupModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.ForumGroup.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.ForumGroup.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.ForumGroup.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}