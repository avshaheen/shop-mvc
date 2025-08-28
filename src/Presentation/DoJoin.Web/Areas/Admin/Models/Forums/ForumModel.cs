using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Forums;

/// <summary>
/// Represents a forum list model
/// </summary>
public partial record ForumModel : BaseDoJoinEntityModel
{
    #region Ctor

    public ForumModel()
    {
        ForumGroups = new List<ForumGroupModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.Forum.Fields.ForumGroupId")]
    public int ForumGroupId { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.Forum.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.Forum.Fields.Description")]
    public string Description { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.Forum.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Forums.Forum.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    public List<ForumGroupModel> ForumGroups { get; set; }

    #endregion
}