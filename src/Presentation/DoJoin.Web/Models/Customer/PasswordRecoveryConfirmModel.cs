using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Customer;

public partial record PasswordRecoveryConfirmModel : BaseDoJoinModel
{
    [NoTrim]
    [DataType(DataType.Password)]
    [DoJoinResourceDisplayName("Account.PasswordRecovery.NewPassword")]
    public string NewPassword { get; set; }

    [NoTrim]
    [DataType(DataType.Password)]
    [DoJoinResourceDisplayName("Account.PasswordRecovery.ConfirmNewPassword")]
    public string ConfirmNewPassword { get; set; }

    public bool DisablePasswordChanging { get; set; }
    public string Result { get; set; }

    public string ReturnUrl { get; set; }
}