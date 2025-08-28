using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Newsletter;

public partial record NewsletterBoxModel : BaseDoJoinModel
{
    public bool AllowToUnsubscribe { get; set; }
    public bool DisplayCaptcha { get; set; }
    [DataType(DataType.EmailAddress)]
    public string NewsletterEmail { get; set; }
    public bool IsReCaptchaV3 { get; set; }
    public string ReCaptchaPublicKey { get; set; }
}