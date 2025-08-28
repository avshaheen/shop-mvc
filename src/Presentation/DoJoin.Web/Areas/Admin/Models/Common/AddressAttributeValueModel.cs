using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Common;

/// <summary>
/// Represents an address attribute value model
/// </summary>
public partial record AddressAttributeValueModel : BaseDoJoinEntityModel, ILocalizedModel<AddressAttributeValueLocalizedModel>
{
    #region Ctor

    public AddressAttributeValueModel()
    {
        Locales = new List<AddressAttributeValueLocalizedModel>();
    }

    #endregion

    #region Properties

    public int AttributeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Values.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Values.Fields.IsPreSelected")]
    public bool IsPreSelected { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Values.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<AddressAttributeValueLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record AddressAttributeValueLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.AddressAttributes.Values.Fields.Name")]
    public string Name { get; set; }
}