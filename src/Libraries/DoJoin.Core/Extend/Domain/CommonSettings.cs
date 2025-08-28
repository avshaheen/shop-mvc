using DoJoin.Core.Configuration;

namespace DoJoin.Core.Domain.Common;

/// <summary>
/// Common settings
/// </summary>
public partial class CommonSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value last success clear cache
    /// </summary>
    public DateTime LastSuccessClearCache { get; set; }
    public int TagHelperCacheExpiresAfterMins { get; set; }
    public bool TagHelperCachingEnabled { get; set; }
    public bool LogSuccessResponses { get; set; }
}