using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Messages.Caching;

/// <summary>
/// Represents a message template cache event consumer
/// </summary>
public partial class MessageTemplateCacheEventConsumer : CacheEventConsumer<MessageTemplate>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(MessageTemplate entity)
    {
        await RemoveByPrefixAsync(DoJoinMessageDefaults.MessageTemplatesByNamePrefix, entity.Name);
    }
}