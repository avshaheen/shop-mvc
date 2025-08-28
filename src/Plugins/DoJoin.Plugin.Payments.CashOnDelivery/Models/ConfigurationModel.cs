using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Payments.CashOnDelivery.Models;

public record ConfigurationModel : BaseDoJoinModel, ILocalizedModel<ConfigurationLocalizedModel>
{
    public ConfigurationModel()
    {
        Locales = new List<ConfigurationLocalizedModel>();
    }

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Plugins.Payment.CashOnDelivery.AdditionalFee")]
    public decimal AdditionalFee { get; set; }

    public bool AdditionalFee_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Plugins.Payment.CashOnDelivery.AdditionalFeePercentage")]
    public bool AdditionalFeePercentage { get; set; }

    public bool AdditionalFeePercentage_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Plugins.Payment.CashOnDelivery.DescriptionText")]
    public string DescriptionText { get; set; }

    public bool DescriptionText_OverrideForStore { get; set; }

    public IList<ConfigurationLocalizedModel> Locales { get; set; }

    [DoJoinResourceDisplayName("Plugins.Payment.CashOnDelivery.ShippableProductRequired")]
    public bool ShippableProductRequired { get; set; }

    public bool ShippableProductRequired_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Plugins.Payment.CashOnDelivery.SkipPaymentInfo")]
    public bool SkipPaymentInfo { get; set; }

    public bool SkipPaymentInfo_OverrideForStore { get; set; }
}