using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Localization;

/// <summary>
/// Represents a language model
/// </summary>
public partial record LanguageModel : BaseDoJoinEntityModel, IStoreMappingSupportedModel
{
    #region Ctor

    public LanguageModel()
    {
        AvailableCurrencies = new List<SelectListItem>();
        AvailableFlagImages = new List<SelectListItem>();
        SelectedStoreIds = new List<int>();
        AvailableStores = new List<SelectListItem>();
        LocaleResourceSearchModel = new LocaleResourceSearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.LanguageCulture")]
    public string LanguageCulture { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.UniqueSeoCode")]
    public string UniqueSeoCode { get; set; }

    //flags
    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.FlagImageFileName")]
    public string FlagImageFileName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.Rtl")]
    public bool Rtl { get; set; }

    //default currency
    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.DefaultCurrency")]
    public int DefaultCurrencyId { get; set; }

    public IList<SelectListItem> AvailableCurrencies { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.Published")]
    public bool Published { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    //store mapping
    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Fields.LimitedToStores")]
    public IList<int> SelectedStoreIds { get; set; }

    public IList<SelectListItem> AvailableFlagImages { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    // search
    public LocaleResourceSearchModel LocaleResourceSearchModel { get; set; }

    #endregion
}