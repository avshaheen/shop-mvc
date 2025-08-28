using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

/// <summary>
/// Represents a newsletter subscription model
/// </summary>
public partial record NewsletterSubscriptionModel : BaseDoJoinEntityModel
{
    #region Properties

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Active")]
    public bool Active { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Store")]
    public string StoreName { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Language")]
    public string LanguageName { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.CreatedOn")]
    public string CreatedOn { get; set; }

    #endregion
}