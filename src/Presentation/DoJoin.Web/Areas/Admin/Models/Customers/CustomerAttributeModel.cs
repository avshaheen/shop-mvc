using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer attribute model
/// </summary>
public partial record CustomerAttributeModel : BaseDoJoinEntityModel, ILocalizedModel<CustomerAttributeLocalizedModel>
{
    #region Ctor

    public CustomerAttributeModel()
    {
        Locales = new List<CustomerAttributeLocalizedModel>();
        CustomerAttributeValueSearchModel = new CustomerAttributeValueSearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Fields.IsRequired")]
    public bool IsRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Fields.AttributeControlType")]
    public int AttributeControlTypeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Fields.AttributeControlType")]
    public string AttributeControlTypeName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<CustomerAttributeLocalizedModel> Locales { get; set; }

    public CustomerAttributeValueSearchModel CustomerAttributeValueSearchModel { get; set; }

    #endregion
}

public partial record CustomerAttributeLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerAttributes.Fields.Name")]
    public string Name { get; set; }
}