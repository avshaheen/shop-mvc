using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Core;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Customer;

public partial record RegisterModel : BaseDoJoinModel
{
    public RegisterModel()
    {
        AvailableTimeZones = new List<SelectListItem>();
        AvailableCountries = new List<SelectListItem>();
        AvailableStates = new List<SelectListItem>();
        CustomerAttributes = new List<CustomerAttributeModel>();
        GdprConsents = new List<GdprConsentModel>();
    }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Account.Fields.Email")]
    public string Email { get; set; }

    public bool EnteringEmailTwice { get; set; }
    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Account.Fields.ConfirmEmail")]
    public string ConfirmEmail { get; set; }

    public bool UsernamesEnabled { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.Username")]
    public string Username { get; set; }

    public bool CheckUsernameAvailabilityEnabled { get; set; }

    [NoTrim]
    [DataType(DataType.Password)]
    [DoJoinResourceDisplayName("Account.Fields.Password")]
    public string Password { get; set; }

    [NoTrim]
    [DataType(DataType.Password)]
    [DoJoinResourceDisplayName("Account.Fields.ConfirmPassword")]
    public string ConfirmPassword { get; set; }

    //form fields & properties
    public bool GenderEnabled { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.Gender")]
    public string Gender { get; set; }

    public bool NeutralGenderEnabled { get; set; }

    public bool FirstNameEnabled { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.FirstName")]
    public string FirstName { get; set; }
    public bool FirstNameRequired { get; set; }
    public bool LastNameEnabled { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.LastName")]
    public string LastName { get; set; }
    public bool LastNameRequired { get; set; }

    public bool DateOfBirthEnabled { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.DateOfBirth")]
    public int? DateOfBirthDay { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.DateOfBirth")]
    public int? DateOfBirthMonth { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.DateOfBirth")]
    public int? DateOfBirthYear { get; set; }
    public bool DateOfBirthRequired { get; set; }
    public DateTime? ParseDateOfBirth()
    {
        return CommonHelper.ParseDate(DateOfBirthYear, DateOfBirthMonth, DateOfBirthDay);
    }

    public bool CompanyEnabled { get; set; }
    public bool CompanyRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.Company")]
    public string Company { get; set; }

    public bool StreetAddressEnabled { get; set; }
    public bool StreetAddressRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.StreetAddress")]
    public string StreetAddress { get; set; }

    public bool StreetAddress2Enabled { get; set; }
    public bool StreetAddress2Required { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.StreetAddress2")]
    public string StreetAddress2 { get; set; }

    public bool ZipPostalCodeEnabled { get; set; }
    public bool ZipPostalCodeRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.ZipPostalCode")]
    public string ZipPostalCode { get; set; }

    public bool CityEnabled { get; set; }
    public bool CityRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.City")]
    public string City { get; set; }

    public bool CountyEnabled { get; set; }
    public bool CountyRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.County")]
    public string County { get; set; }

    public bool CountryEnabled { get; set; }
    public bool CountryRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.Country")]
    public int CountryId { get; set; }
    public IList<SelectListItem> AvailableCountries { get; set; }

    public bool StateProvinceEnabled { get; set; }
    public bool StateProvinceRequired { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.StateProvince")]
    public int StateProvinceId { get; set; }
    public IList<SelectListItem> AvailableStates { get; set; }

    public bool PhoneEnabled { get; set; }
    public bool PhoneRequired { get; set; }
    [DataType(DataType.PhoneNumber)]
    [DoJoinResourceDisplayName("Account.Fields.Phone")]
    public string Phone { get; set; }

    public bool FaxEnabled { get; set; }
    public bool FaxRequired { get; set; }
    [DataType(DataType.PhoneNumber)]
    [DoJoinResourceDisplayName("Account.Fields.Fax")]
    public string Fax { get; set; }

    public bool NewsletterEnabled { get; set; }
    [DoJoinResourceDisplayName("Account.Fields.Newsletter")]
    public bool Newsletter { get; set; }

    public bool AcceptPrivacyPolicyEnabled { get; set; }
    public bool AcceptPrivacyPolicyPopup { get; set; }

    //time zone
    [DoJoinResourceDisplayName("Account.Fields.TimeZone")]
    public string TimeZoneId { get; set; }
    public bool AllowCustomersToSetTimeZone { get; set; }
    public IList<SelectListItem> AvailableTimeZones { get; set; }

    //EU VAT
    [DoJoinResourceDisplayName("Account.Fields.VatNumber")]
    public string VatNumber { get; set; }
    public bool DisplayVatNumber { get; set; }

    public bool HoneypotEnabled { get; set; }
    public bool DisplayCaptcha { get; set; }

    public IList<CustomerAttributeModel> CustomerAttributes { get; set; }

    public IList<GdprConsentModel> GdprConsents { get; set; }
}