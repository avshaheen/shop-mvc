using DoJoin.Core.Domain.Catalog;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record AddressAttributeModel : BaseDoJoinEntityModel
{
    public AddressAttributeModel()
    {
        Values = new List<AddressAttributeValueModel>();
    }

    public string ControlId { get; set; }

    public string Name { get; set; }

    public bool IsRequired { get; set; }

    /// <summary>
    /// Default value for textboxes
    /// </summary>
    public string DefaultValue { get; set; }

    public AttributeControlType AttributeControlType { get; set; }

    public IList<AddressAttributeValueModel> Values { get; set; }
}

public partial record AddressAttributeValueModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public bool IsPreSelected { get; set; }
}