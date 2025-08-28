using DoJoin.Web.Areas.Admin.Models.Localization;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Common;

/// <summary>
/// Represents an admin language selector model
/// </summary>
public partial record LanguageSelectorModel : BaseDoJoinModel
{
    #region Ctor

    public LanguageSelectorModel()
    {
        AvailableLanguages = new List<LanguageModel>();
    }

    #endregion

    #region Properties

    public IList<LanguageModel> AvailableLanguages { get; set; }

    public LanguageModel CurrentLanguage { get; set; }

    #endregion
}