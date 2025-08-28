using DoJoin.Core;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Domain
{
    public class MarkerLimitationPoints : BaseEntity
    {

        /// <summary>
        /// Gets or sets the MarkerLimitationId
        /// </summary>
        public int MarkerLimitationId { get; set; }
        /// <summary>
        /// Gets or sets the Latitude
        /// </summary>
        public decimal? Latitude { get; set; }

        /// <summary>
        /// Gets or sets the Longitude
        /// </summary>
        public decimal? Longitude { get; set; }


    }
}