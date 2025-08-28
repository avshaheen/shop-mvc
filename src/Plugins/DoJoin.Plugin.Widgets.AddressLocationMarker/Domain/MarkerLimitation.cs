using DoJoin.Core;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Domain
{
    public class MarkerLimitation : BaseEntity
    {
        public string Color { get; set; }
        public string FillColor { get; set; }
        public string BindPopup { get; set; }
        public bool Disabled { get; set; }
        public decimal OrderShippingInclTaxValue { get; set; }
        public decimal OrderShippingExclTaxValue { get; set; }
        public int ShippingMethodId { get; set; }
    }
}