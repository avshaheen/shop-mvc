namespace DoJoin.Core.Configuration;

/// <summary>
/// Represents hosting configuration parameters
/// </summary>
public partial class HostingConfig : IConfig
{
    /// <summary>
    /// Gets or sets the header used to retrieve the value for the host header
    /// </summary>
    public string ForwardedHostHeaderName { get; protected set; } = string.Empty;
}