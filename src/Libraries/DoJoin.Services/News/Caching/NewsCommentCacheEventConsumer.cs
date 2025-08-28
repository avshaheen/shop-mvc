using DoJoin.Core.Domain.News;
using DoJoin.Services.Caching;

namespace DoJoin.Services.News.Caching;

/// <summary>
/// Represents a news comment cache event consumer
/// </summary>
public partial class NewsCommentCacheEventConsumer : CacheEventConsumer<NewsComment>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(NewsComment entity)
    {
        await RemoveByPrefixAsync(DoJoinNewsDefaults.NewsCommentsNumberPrefix, entity.NewsItemId);
    }
}