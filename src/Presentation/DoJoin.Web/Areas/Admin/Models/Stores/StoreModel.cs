using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Stores;

/// <summary>
/// Represents a store model
/// </summary>
public partial record StoreModel : BaseDoJoinEntityModel, ILocalizedModel<StoreLocalizedModel>
{
    #region Ctor

    public StoreModel()
    {
        Locales = new List<StoreLocalizedModel>();
        AvailableLanguages = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.Url")]
    public string Url { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.SslEnabled")]
    public virtual bool SslEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.Hosts")]
    public string Hosts { get; set; }

    //default language
    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultLanguage")]
    public int DefaultLanguageId { get; set; }

    public IList<SelectListItem> AvailableLanguages { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.CompanyName")]
    public string CompanyName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.CompanyAddress")]
    public string CompanyAddress { get; set; }

    [DataType(DataType.PhoneNumber)]
    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.CompanyPhoneNumber")]
    public string CompanyPhoneNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.CompanyVat")]
    public string CompanyVat { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultMetaKeywords")]
    public string DefaultMetaKeywords { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultMetaDescription")]
    public string DefaultMetaDescription { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultTitle")]
    public string DefaultTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.HomepageTitle")]
    public string HomepageTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.HomepageDescription")]
    public string HomepageDescription { get; set; }

    public IList<StoreLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record StoreLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultMetaKeywords")]
    public string DefaultMetaKeywords { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultMetaDescription")]
    public string DefaultMetaDescription { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.DefaultTitle")]
    public string DefaultTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.HomepageTitle")]
    public string HomepageTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Stores.Fields.HomepageDescription")]
    public string HomepageDescription { get; set; }
}