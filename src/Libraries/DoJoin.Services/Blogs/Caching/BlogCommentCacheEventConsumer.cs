using DoJoin.Core.Domain.Blogs;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Blogs.Caching;

/// <summary>
/// Represents a blog comment cache event consumer
/// </summary>
public partial class BlogCommentCacheEventConsumer : CacheEventConsumer<BlogComment>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(BlogComment entity)
    {
        await RemoveByPrefixAsync(DoJoinBlogsDefaults.BlogCommentsNumberPrefix, entity.BlogPostId);
    }
}