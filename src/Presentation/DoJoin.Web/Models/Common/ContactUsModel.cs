using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Common;

public partial record ContactUsModel : BaseDoJoinModel
{
    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("ContactUs.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("ContactUs.Subject")]
    public string Subject { get; set; }
    public bool SubjectEnabled { get; set; }

    [DoJoinResourceDisplayName("ContactUs.Enquiry")]
    public string Enquiry { get; set; }

    [DoJoinResourceDisplayName("ContactUs.FullName")]
    public string FullName { get; set; }

    public bool SuccessfullySent { get; set; }
    public string Result { get; set; }

    public bool DisplayCaptcha { get; set; }
}