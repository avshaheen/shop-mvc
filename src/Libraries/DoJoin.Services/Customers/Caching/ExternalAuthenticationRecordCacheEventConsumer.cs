using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Customers.Caching;

/// <summary>
/// Represents an external authentication record cache event consumer
/// </summary>
public partial class ExternalAuthenticationRecordCacheEventConsumer : CacheEventConsumer<ExternalAuthenticationRecord>
{
}