using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Common;

/// <summary>
/// Represents an address attribute model
/// </summary>
public partial record AddressAttributeModel : BaseDoJoinEntityModel, ILocalizedModel<AddressAttributeLocalizedModel>
{
    #region Ctor

    public AddressAttributeModel()
    {
        Locales = new List<AddressAttributeLocalizedModel>();
        AddressAttributeValueSearchModel = new AddressAttributeValueSearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Fields.IsRequired")]
    public bool IsRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Fields.AttributeControlType")]
    public int AttributeControlTypeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Fields.AttributeControlType")]
    public string AttributeControlTypeName { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<AddressAttributeLocalizedModel> Locales { get; set; }

    public AddressAttributeValueSearchModel AddressAttributeValueSearchModel { get; set; }

    #endregion
}

public partial record AddressAttributeLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Fields.Name")]
    public string Name { get; set; }
}