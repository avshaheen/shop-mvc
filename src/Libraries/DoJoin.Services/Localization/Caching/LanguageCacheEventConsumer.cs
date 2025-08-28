using DoJoin.Core.Domain.Localization;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Localization.Caching;

/// <summary>
/// Represents a language cache event consumer
/// </summary>
public partial class LanguageCacheEventConsumer : CacheEventConsumer<Language>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Language entity)
    {
        await RemoveAsync(DoJoinLocalizationDefaults.LocaleStringResourcesAllPublicCacheKey, entity);
        await RemoveAsync(DoJoinLocalizationDefaults.LocaleStringResourcesAllAdminCacheKey, entity);
        await RemoveAsync(DoJoinLocalizationDefaults.LocaleStringResourcesAllCacheKey, entity);
        await RemoveByPrefixAsync(DoJoinLocalizationDefaults.LocaleStringResourcesByNamePrefix, entity);
    }
}