using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Customers.Caching;

/// <summary>
/// Represents a customer password cache event consumer
/// </summary>
public partial class CustomerPasswordCacheEventConsumer : CacheEventConsumer<CustomerPassword>
{
}