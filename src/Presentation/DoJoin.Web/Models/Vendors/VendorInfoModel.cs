using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Vendors;

public partial record VendorInfoModel : BaseDoJoinModel
{
    public VendorInfoModel()
    {
        VendorAttributes = new List<VendorAttributeModel>();
    }

    [DoJoinResourceDisplayName("Account.VendorInfo.Name")]
    public string Name { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Account.VendorInfo.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("Account.VendorInfo.Description")]
    public string Description { get; set; }

    [DoJoinResourceDisplayName("Account.VendorInfo.Picture")]
    public string PictureUrl { get; set; }

    public IList<VendorAttributeModel> VendorAttributes { get; set; }
}