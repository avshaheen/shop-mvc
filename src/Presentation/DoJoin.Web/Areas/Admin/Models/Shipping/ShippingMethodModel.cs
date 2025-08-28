using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a shipping method model
/// </summary>
public partial record ShippingMethodModel : BaseDoJoinEntityModel, ILocalizedModel<ShippingMethodLocalizedModel>
{
    #region Ctor

    public ShippingMethodModel()
    {
        Locales = new List<ShippingMethodLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Methods.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Methods.Fields.Description")]
    public string Description { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Methods.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<ShippingMethodLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record ShippingMethodLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Methods.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Methods.Fields.Description")]
    public string Description { get; set; }
}