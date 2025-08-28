using DoJoin.Core.Domain.Catalog;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record CustomerAttributeModel : BaseDoJoinEntityModel
{
    public CustomerAttributeModel()
    {
        Values = new List<CustomerAttributeValueModel>();
    }

    public string Name { get; set; }

    public bool IsRequired { get; set; }

    /// <summary>
    /// Default value for textboxes
    /// </summary>
    public string DefaultValue { get; set; }

    public AttributeControlType AttributeControlType { get; set; }

    public IList<CustomerAttributeValueModel> Values { get; set; }

}

public partial record CustomerAttributeValueModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public bool IsPreSelected { get; set; }
}