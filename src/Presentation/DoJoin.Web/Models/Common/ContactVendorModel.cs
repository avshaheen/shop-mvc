using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Common;

public partial record ContactVendorModel : BaseDoJoinModel
{
    public int VendorId { get; set; }
    public string VendorName { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("ContactVendor.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("ContactVendor.Subject")]
    public string Subject { get; set; }
    public bool SubjectEnabled { get; set; }

    [DoJoinResourceDisplayName("ContactVendor.Enquiry")]
    public string Enquiry { get; set; }

    [DoJoinResourceDisplayName("ContactVendor.FullName")]
    public string FullName { get; set; }

    public bool SuccessfullySent { get; set; }
    public string Result { get; set; }

    public bool DisplayCaptcha { get; set; }
}