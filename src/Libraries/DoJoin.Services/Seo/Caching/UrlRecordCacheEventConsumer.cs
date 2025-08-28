using DoJoin.Core.Domain.Seo;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Seo.Caching;

/// <summary>
/// Represents an URL record cache event consumer
/// </summary>
public partial class UrlRecordCacheEventConsumer : CacheEventConsumer<UrlRecord>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(UrlRecord entity)
    {
        await RemoveAsync(DoJoinSeoDefaults.UrlRecordCacheKey, entity.EntityId, entity.EntityName, entity.LanguageId);
        await RemoveAsync(DoJoinSeoDefaults.UrlRecordBySlugCacheKey, entity.Slug);
        await RemoveAsync(DoJoinSeoDefaults.UrlRecordEntityIdLookupCacheKey, entity.LanguageId);
        await RemoveAsync(DoJoinSeoDefaults.UrlRecordSlugLookupCacheKey);
    }
}