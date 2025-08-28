using DoJoin.Core.Domain.Security;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Security.Caching;

/// <summary>
/// Represents a permission record-customer role mapping cache event consumer
/// </summary>
public partial class PermissionRecordCustomerRoleMappingCacheEventConsumer : CacheEventConsumer<PermissionRecordCustomerRoleMapping>
{
}