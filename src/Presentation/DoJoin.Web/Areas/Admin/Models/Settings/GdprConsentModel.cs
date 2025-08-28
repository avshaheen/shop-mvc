using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a GDPR consent model
/// </summary>
public partial record GdprConsentModel : BaseDoJoinEntityModel, ILocalizedModel<GdprConsentLocalizedModel>
{
    #region Ctor

    public GdprConsentModel()
    {
        Locales = new List<GdprConsentLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Gdpr.Consent.Message")]
    public string Message { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Gdpr.Consent.IsRequired")]
    public bool IsRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Gdpr.Consent.RequiredMessage")]
    public string RequiredMessage { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Gdpr.Consent.DisplayDuringRegistration")]
    public bool DisplayDuringRegistration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Gdpr.Consent.DisplayOnCustomerInfoPage")]
    public bool DisplayOnCustomerInfoPage { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Gdpr.Consent.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<GdprConsentLocalizedModel> Locales { get; set; }

    #endregion
}