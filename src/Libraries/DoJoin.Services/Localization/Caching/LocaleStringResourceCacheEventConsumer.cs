using DoJoin.Core.Domain.Localization;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Localization.Caching;

/// <summary>
/// Represents a locale string resource cache event consumer
/// </summary>
public partial class LocaleStringResourceCacheEventConsumer : CacheEventConsumer<LocaleStringResource>
{
    /// <summary>
    /// Clear cache by entity event type
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(LocaleStringResource entity)
    {
        await RemoveAsync(DoJoinLocalizationDefaults.LocaleStringResourcesAllPublicCacheKey, entity.LanguageId);
        await RemoveAsync(DoJoinLocalizationDefaults.LocaleStringResourcesAllAdminCacheKey, entity.LanguageId);
        await RemoveAsync(DoJoinLocalizationDefaults.LocaleStringResourcesAllCacheKey, entity.LanguageId);
        await RemoveByPrefixAsync(DoJoinLocalizationDefaults.LocaleStringResourcesByNamePrefix, entity.LanguageId);
    }
}