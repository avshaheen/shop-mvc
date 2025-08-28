using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor attribute value model
/// </summary>
public partial record VendorAttributeValueModel : BaseDoJoinEntityModel, ILocalizedModel<VendorAttributeValueLocalizedModel>
{
    #region Ctor

    public VendorAttributeValueModel()
    {
        Locales = new List<VendorAttributeValueLocalizedModel>();
    }

    #endregion

    #region Properties

    public int AttributeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Values.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Values.Fields.IsPreSelected")]
    public bool IsPreSelected { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Values.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<VendorAttributeValueLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record VendorAttributeValueLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Values.Fields.Name")]
    public string Name { get; set; }
}