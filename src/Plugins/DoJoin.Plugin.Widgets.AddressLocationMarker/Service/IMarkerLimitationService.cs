using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Service
{
    /// <summary>
    /// MarkerLimitation service interface
    /// </summary>
    public partial interface IMarkerLimitationService
    {
        /// <summary>
        /// Gets aMarker Limitation collection
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Marker Limitation collection
        /// </returns>
        Task<IList<MarkerLimitation>> GetAllLimitationsAsync();


        /// <summary>
        /// Inserts MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertMarkerLimitationAsync(MarkerLimitation markerLimitation);

        /// <summary>
        /// Gets a MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task<MarkerLimitation> GetMarkerLimitationByIdAsync(int markerLimitationId);

        /// <summary>
        /// Gets a Points collection By MarkerLimitationId
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Marker Limitation points collection
        /// </returns>
        Task<IList<MarkerLimitationPoints>> GetPointsByMarkerLimitationIdAsync(int markerLimitationId);

        /// <summary>
        /// Update MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateMarkerLimitationAsync(MarkerLimitation markerLimitation);


        /// <summary>
        /// Delete a MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteMarkerLimitationAsync(MarkerLimitation markerLimitation);

        /// <summary>
        /// Insert a markerLimitationPoints
        /// </summary>
        /// <param name="markerLimitationPoints">MarkerLimitationPoints</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertMarkerLimitationPointsAsync(MarkerLimitationPoints markerLimitationPoints);


        /// <summary>
        /// Delete all points of markerLimitation
        /// </summary>
        /// <param name="markerLimitationId">MarkerLimitation identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteAllMarkerLimitationPointsAsync(int markerLimitationId);
    }
}
