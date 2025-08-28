using DoJoin.Core.Configuration;

namespace DoJoin.Core.Domain.Security;

/// <summary>
/// Security settings
/// </summary>
public partial class SecuritySettings : ISettings
{
    public List<string> IpBlackList { get; set; }

}