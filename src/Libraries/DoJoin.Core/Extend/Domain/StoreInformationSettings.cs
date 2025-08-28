using DoJoin.Core.Configuration;

namespace DoJoin.Core.Domain;

/// <summary>
/// Store information settings
/// </summary>
public partial class StoreInformationSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value of LinkedIn URL of the site
    /// </summary>
    public string LinkedInLink { get; set; }

    /// <summary>
    /// Gets or sets a value of WhatsApp URL of the site
    /// </summary>
    public string WhatsAppLink { get; set; }

    /// <summary>
    /// Gets or sets a value of AppleStoreLink URL of the site
    /// </summary>
    public string AppleStoreLink { get; set; }

    /// <summary>
    /// Gets or sets a value of GooglePlayStoreLink URL of the site
    /// </summary>
    public string GooglePlayStoreLink { get; set; }
}