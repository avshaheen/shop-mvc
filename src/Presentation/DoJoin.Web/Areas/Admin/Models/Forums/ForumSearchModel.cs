using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Forums;

/// <summary>
/// Represents a forum search model
/// </summary>
public partial record ForumSearchModel : BaseSearchModel
{
    #region Properties

    public int ForumGroupId { get; set; }

    #endregion
}