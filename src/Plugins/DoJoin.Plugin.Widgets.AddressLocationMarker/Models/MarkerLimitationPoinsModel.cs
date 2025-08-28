using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Models
{
    public record MarkerLimitationPointsModel : BaseDoJoinModel
    {
        /// <summary>
        /// Gets or sets the Latitude
        /// </summary>
        public string Latitude { get; set; }

        /// <summary>
        /// Gets or sets the Longitude
        /// </summary>
        public string Longitude { get; set; }
    }
}