using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Payments.CashOnDelivery.Models;

public record ConfigurationLocalizedModel : ILocalizedLocaleModel
{
    [DoJoinResourceDisplayName("Plugins.Payment.CashOnDelivery.DescriptionText")]
    public string DescriptionText { get; set; }

    public int LanguageId { get; set; }
}
