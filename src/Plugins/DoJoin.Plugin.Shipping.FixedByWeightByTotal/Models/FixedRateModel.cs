using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Shipping.FixedByWeightByTotal.Models;

public record FixedRateModel : BaseDoJoinModel
{
    public int ShippingMethodId { get; set; }

    [DoJoinResourceDisplayName("Plugins.Shipping.FixedByWeightByTotal.Fields.ShippingMethod")]
    public string ShippingMethodName { get; set; }

    [DoJoinResourceDisplayName("Plugins.Shipping.FixedByWeightByTotal.Fields.Rate")]
    public decimal Rate { get; set; }

    [UIHint("Int32Nullable")]
    [DoJoinResourceDisplayName("Plugins.Shipping.FixedByWeightByTotal.Fields.TransitDays")]
    public int? TransitDays { get; set; }
}