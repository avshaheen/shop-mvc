using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Core.Domain.Messages;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

/// <summary>
/// Represents an email account model
/// </summary>
public partial record EmailAccountModel : BaseDoJoinEntityModel
{
    #region Properties

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.DisplayName")]
    public string DisplayName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.Host")]
    public string Host { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.Port")]
    public int Port { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.Username")]
    public string Username { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.Password")]
    [NoTrim]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.EnableSsl")]
    public bool EnableSsl { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.IsDefaultEmailAccount")]
    public bool IsDefaultEmailAccount { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.SendTestEmailTo")]
    public string SendTestEmailTo { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.MaxNumberOfEmails")]
    public int MaxNumberOfEmails { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.EmailAuthenticationMethod")]
    public EmailAuthenticationMethod EmailAuthenticationMethod { get; set; }
    public List<SelectListItem> AvailableEmailAuthenticationMethods { get; set; } = new();

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.ClientId")]
    public string ClientId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.ClientSecret")]
    [NoTrim]
    [DataType(DataType.Password)]
    public string ClientSecret { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.EmailAccounts.Fields.TenantId")]
    public string TenantId { get; set; }

    public string AuthUrl { get; set; }

    #endregion
}