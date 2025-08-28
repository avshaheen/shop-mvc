using DoJoin.Core.Configuration;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker
{
    public class AddressLocationMarkerSettings : ISettings
    {
        public string BackEndAddressModel { get; set; }
        public string FrontEndAddressModel { get; set; }
        public string DefaultLat { get; set; }
        public string DefaultLng { get; set; }
        public int LastZoom { get; set; }
    }
}
