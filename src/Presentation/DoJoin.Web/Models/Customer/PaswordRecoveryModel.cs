using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Customer;

public partial record PasswordRecoveryModel : BaseDoJoinModel
{
    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Account.PasswordRecovery.Email")]
    public string Email { get; set; }

    public bool DisplayCaptcha { get; set; }
}