using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Vendors;

public partial record ApplyVendorModel : BaseDoJoinModel
{
    public ApplyVendorModel()
    {
        VendorAttributes = new List<VendorAttributeModel>();
    }

    [DoJoinResourceDisplayName("Vendors.ApplyAccount.Name")]
    public string Name { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Vendors.ApplyAccount.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("Vendors.ApplyAccount.Description")]
    public string Description { get; set; }

    public IList<VendorAttributeModel> VendorAttributes { get; set; }

    public bool DisplayCaptcha { get; set; }

    public bool TermsOfServiceEnabled { get; set; }
    public bool TermsOfServicePopup { get; set; }

    public bool DisableFormInput { get; set; }
    public string Result { get; set; }
}