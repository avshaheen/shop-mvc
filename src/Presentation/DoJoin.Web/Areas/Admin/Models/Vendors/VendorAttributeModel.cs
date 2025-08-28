using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor attribute model
/// </summary>
public partial record VendorAttributeModel : BaseDoJoinEntityModel, ILocalizedModel<VendorAttributeLocalizedModel>
{
    #region Ctor

    public VendorAttributeModel()
    {
        Locales = new List<VendorAttributeLocalizedModel>();
        VendorAttributeValueSearchModel = new VendorAttributeValueSearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Fields.IsRequired")]
    public bool IsRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Fields.AttributeControlType")]
    public int AttributeControlTypeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Fields.AttributeControlType")]
    public string AttributeControlTypeName { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<VendorAttributeLocalizedModel> Locales { get; set; }

    public VendorAttributeValueSearchModel VendorAttributeValueSearchModel { get; set; }

    #endregion
}

public partial record VendorAttributeLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Vendors.VendorAttributes.Fields.Name")]
    public string Name { get; set; }
}