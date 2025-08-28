using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Models
{
    public record ConfigurationModel : BaseDoJoinModel
    {

        public int ActiveStoreScopeConfiguration { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.BackEndAddressModel")]
        public string BackEndAddressModel { get; set; }   
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.FrontEndAddressModel")]
        public string FrontEndAddressModel { get; set; }


        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.DefaultLat")]
        public string DefaultLat { get; set; }
        public bool DefaultLat_OverrideForStore { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.DefaultLng")]
        public string DefaultLng { get; set; }
        public bool DefaultLng_OverrideForStore { get; set; }
    }
}