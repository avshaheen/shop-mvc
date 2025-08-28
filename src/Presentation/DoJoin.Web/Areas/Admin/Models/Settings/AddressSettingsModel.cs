using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents an address settings model
/// </summary>
public partial record AddressSettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Ctor

    public AddressSettingsModel()
    {
        AvailableCountries = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CompanyEnabled")]
    public bool CompanyEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CompanyRequired")]
    public bool CompanyRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.StreetAddressEnabled")]
    public bool StreetAddressEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.StreetAddressRequired")]
    public bool StreetAddressRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.StreetAddress2Enabled")]
    public bool StreetAddress2Enabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.StreetAddress2Required")]
    public bool StreetAddress2Required { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.ZipPostalCodeEnabled")]
    public bool ZipPostalCodeEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.ZipPostalCodeRequired")]
    public bool ZipPostalCodeRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CityEnabled")]
    public bool CityEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CityRequired")]
    public bool CityRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CountyEnabled")]
    public bool CountyEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CountyRequired")]
    public bool CountyRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.CountryEnabled")]
    public bool CountryEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.DefaultCountry")]
    public int? DefaultCountryId { get; set; }
    public IList<SelectListItem> AvailableCountries { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.StateProvinceEnabled")]
    public bool StateProvinceEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.PhoneEnabled")]
    public bool PhoneEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.PhoneRequired")]
    public bool PhoneRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.FaxEnabled")]
    public bool FaxEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AddressFormFields.FaxRequired")]
    public bool FaxRequired { get; set; }

    #endregion
}