using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer attribute value model
/// </summary>
public partial record CustomerAttributeValueModel : BaseDoJoinEntityModel, ILocalizedModel<CustomerAttributeValueLocalizedModel>
{
    #region Ctor

    public CustomerAttributeValueModel()
    {
        Locales = new List<CustomerAttributeValueLocalizedModel>();
    }

    #endregion

    #region Properties

    public int AttributeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Values.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Values.Fields.IsPreSelected")]
    public bool IsPreSelected { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Values.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<CustomerAttributeValueLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record CustomerAttributeValueLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Values.Fields.Name")]
    public string Name { get; set; }
}