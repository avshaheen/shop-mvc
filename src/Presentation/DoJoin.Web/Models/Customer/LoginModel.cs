using System.ComponentModel.DataAnnotations;
using DoJoin.Core.Domain.Customers;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Customer;

public partial record LoginModel : BaseDoJoinModel
{
    public bool CheckoutAsGuest { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Account.Login.Fields.Email")]
    public string Email { get; set; }

    public bool UsernamesEnabled { get; set; }

    public UserRegistrationType RegistrationType { get; set; }

    [DoJoinResourceDisplayName("Account.Login.Fields.Username")]
    public string Username { get; set; }

    [DataType(DataType.Password)]
    [NoTrim]
    [DoJoinResourceDisplayName("Account.Login.Fields.Password")]
    public string Password { get; set; }

    [DoJoinResourceDisplayName("Account.Login.Fields.RememberMe")]
    public bool RememberMe { get; set; }

    public bool DisplayCaptcha { get; set; }
}