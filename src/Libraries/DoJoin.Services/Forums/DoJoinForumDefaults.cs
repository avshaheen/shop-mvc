using DoJoin.Core.Caching;

namespace DoJoin.Services.Forums;

/// <summary>
/// Represents default values related to forums services
/// </summary>
public static partial class DoJoinForumDefaults
{
    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : forum group ID
    /// </remarks>
    public static CacheKey ForumByForumGroupCacheKey => new("DoJoin.forum.byforumgroup.{0}");

    #endregion
}