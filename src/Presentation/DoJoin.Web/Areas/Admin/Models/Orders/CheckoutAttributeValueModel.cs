using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a checkout attribute value model
/// </summary>
public partial record CheckoutAttributeValueModel : BaseDoJoinEntityModel, ILocalizedModel<CheckoutAttributeValueLocalizedModel>
{
    #region Ctor

    public CheckoutAttributeValueModel()
    {
        Locales = new List<CheckoutAttributeValueLocalizedModel>();
    }

    #endregion

    #region Properties

    public int AttributeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.ColorSquaresRgb")]
    public string ColorSquaresRgb { get; set; }
    public bool DisplayColorSquaresRgb { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.PriceAdjustment")]
    public decimal PriceAdjustment { get; set; }
    public string PrimaryStoreCurrencyCode { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.WeightAdjustment")]
    public decimal WeightAdjustment { get; set; }
    public string BaseWeightIn { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.IsPreSelected")]
    public bool IsPreSelected { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<CheckoutAttributeValueLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record CheckoutAttributeValueLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.CheckoutAttributes.Values.Fields.Name")]
    public string Name { get; set; }
}