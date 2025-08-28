using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Models
{
    public record MarkerLimitationModel : BaseDoJoinEntityModel
    {
        public MarkerLimitationModel()
        {
             Points = new List<MarkerLimitationPointsModel>();
            AvailableShippingMethods = new List<SelectListItem>();
        }
        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.Color")]
        public string Color { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.FillColor")]
        public string FillColor { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.BindPopup")]
        public string BindPopup { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.Disabled")]
        public bool Disabled { get; set; }

        [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderShipping")]
        public decimal OrderShippingInclTaxValue { get; set; }

        [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderShipping")]
        public decimal OrderShippingExclTaxValue { get; set; }


        [DoJoinResourceDisplayName("DoJoin.Plugin.Widgets.AddressLocationMarker.Models.ShippingMethod")]
        public int ShippingMethodId { get; set; }



        public List<MarkerLimitationPointsModel> Points { get; set; }
        public IList<SelectListItem> AvailableShippingMethods { get; set; }
    }
}