using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

/// <summary>
/// Represents a queued email model
/// </summary>
public partial record QueuedEmailModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.Id")]
    public override int Id { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.Priority")]
    public string PriorityName { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.From")]
    public string From { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.FromName")]
    public string FromName { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.To")]
    public string To { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.ToName")]
    public string ToName { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.ReplyTo")]
    public string ReplyTo { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.ReplyToName")]
    public string ReplyToName { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.CC")]
    public string CC { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.Bcc")]
    public string Bcc { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.Subject")]
    public string Subject { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.Body")]
    public string Body { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.AttachmentFilePath")]
    public string AttachmentFilePath { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.AttachedDownload")]
    [UIHint("Download")]
    public int AttachedDownloadId { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.SendImmediately")]
    public bool SendImmediately { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.DontSendBeforeDate")]
    [UIHint("DateTimeNullable")]
    public DateTime? DontSendBeforeDate { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.SentTries")]
    public int SentTries { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.SentOn")]
    public DateTime? SentOn { get; set; }

    [DoJoinResourceDisplayName("Admin.System.QueuedEmails.Fields.EmailAccountName")]
    public string EmailAccountName { get; set; }

    #endregion
}