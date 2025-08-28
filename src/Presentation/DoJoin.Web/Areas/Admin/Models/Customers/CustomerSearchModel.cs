using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer search model
/// </summary>
public partial record CustomerSearchModel : BaseSearchModel, IAclSupportedModel
{
    #region Ctor

    public CustomerSearchModel()
    {
        SelectedCustomerRoleIds = new List<int>();
        AvailableCustomerRoles = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.CustomerRoles")]
    public IList<int> SelectedCustomerRoleIds { get; set; }

    public IList<SelectListItem> AvailableCustomerRoles { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchEmail")]
    public string SearchEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchUsername")]
    public string SearchUsername { get; set; }

    public bool UsernamesEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchFirstName")]
    public string SearchFirstName { get; set; }
    public bool FirstNameEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchLastName")]
    public string SearchLastName { get; set; }
    public bool LastNameEnabled { get; set; }

    [UIHint("DateNullable")]
    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchLastActivityFrom")]
    public DateTime? SearchLastActivityFrom { get; set; }

    [UIHint("DateNullable")]
    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchLastActivityTo")]
    public DateTime? SearchLastActivityTo { get; set; }

    [UIHint("DateNullable")]
    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchRegistrationDateFrom")]
    public DateTime? SearchRegistrationDateFrom { get; set; }

    [UIHint("DateNullable")]
    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchRegistrationDateTo")]
    public DateTime? SearchRegistrationDateTo { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchDateOfBirth")]
    public string SearchDayOfBirth { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchDateOfBirth")]
    public string SearchMonthOfBirth { get; set; }

    public bool DateOfBirthEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchCompany")]
    public string SearchCompany { get; set; }

    public bool CompanyEnabled { get; set; }

    [DataType(DataType.PhoneNumber)]
    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchPhone")]
    public string SearchPhone { get; set; }

    public bool PhoneEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchZipCode")]
    public string SearchZipPostalCode { get; set; }

    public bool ZipPostalCodeEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.List.SearchIpAddress")]
    public string SearchIpAddress { get; set; }

    public bool AvatarEnabled { get; internal set; }

    #endregion
}