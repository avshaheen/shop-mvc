using DoJoin.Core.Caching;
using DoJoin.Data;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Infrastructure.Cache;
using DoJoin.Services.Stores;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Service
{
    /// <summary>
    /// MarkerLimitation service
    /// </summary>
    public partial class MarkerLimitationService : IMarkerLimitationService
    {
        #region Fields

        private readonly IRepository<MarkerLimitation> _markerLimitationRepository;
        private readonly IRepository<MarkerLimitationPoints> _markerLimitationPointsRepository;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IStoreMappingService _storeMappingService;

        #endregion

        #region Ctor

        public MarkerLimitationService(
            IRepository<MarkerLimitation> markerLimitationRepository,
            IRepository<MarkerLimitationPoints> markerLimitationPointsRepository,
            IStaticCacheManager staticCacheManager,
            IStoreMappingService storeMappingService)
        {
            _markerLimitationRepository = markerLimitationRepository;
            _markerLimitationPointsRepository = markerLimitationPointsRepository;
            _staticCacheManager = staticCacheManager;
            _storeMappingService = storeMappingService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a Marker Limitation collection
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Marker Limitation collection
        /// </returns>
        public virtual async Task<IList<MarkerLimitation>> GetAllLimitationsAsync()
        {

            return await _markerLimitationRepository.GetAllAsync( query =>
            {
                return query;

            }, cache => _staticCacheManager.PrepareKeyForDefaultCache(CacheDefaults.MarkerLimitationListKey));
         
        }   
       

        /// <summary>
        /// Inserts MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertMarkerLimitationAsync(MarkerLimitation markerLimitation)
        {
            await _markerLimitationRepository.InsertAsync(markerLimitation);
        }

        /// <summary>
        /// Gets a MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task<MarkerLimitation> GetMarkerLimitationByIdAsync(int markerLimitationId)
        {
           return await _markerLimitationRepository.GetByIdAsync(markerLimitationId, cache => default); 
        }

        /// <summary>
        /// Gets a Points collection By MarkerLimitationId
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Marker Limitation points collection
        /// </returns>
        public virtual async Task<IList<MarkerLimitationPoints>> GetPointsByMarkerLimitationIdAsync(int markerLimitationId)
        {

            return await _markerLimitationPointsRepository.GetAllAsync(query =>
            {
                return query.Where(p => p.MarkerLimitationId == markerLimitationId);

            }, cache => _staticCacheManager.PrepareKeyForDefaultCache(CacheDefaults.MarkerLimitationPointListKey, markerLimitationId));

        }

        /// <summary>
        /// Update MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateMarkerLimitationAsync(MarkerLimitation markerLimitation)
        {
            await _markerLimitationRepository.UpdateAsync(markerLimitation);
        }  
        
        /// <summary>
        /// Delete a MarkerLimitation
        /// </summary>
        /// <param name="markerLimitation">MarkerLimitation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteMarkerLimitationAsync(MarkerLimitation markerLimitation)
        {
            await _markerLimitationRepository.DeleteAsync(markerLimitation);

            // also delete points
            var Points = await GetPointsByMarkerLimitationIdAsync(markerLimitation.Id);
            await _markerLimitationPointsRepository.DeleteAsync(Points);
        }

        /// <summary>
        /// Insert a markerLimitationPoints
        /// </summary>
        /// <param name="markerLimitationPoints">MarkerLimitationPoints</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertMarkerLimitationPointsAsync(MarkerLimitationPoints markerLimitationPoints)
        {
            await _markerLimitationPointsRepository.InsertAsync(markerLimitationPoints);

        }

        /// <summary>
        /// Delete all points of markerLimitation
        /// </summary>
        /// <param name="markerLimitationId">MarkerLimitation identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteAllMarkerLimitationPointsAsync(int markerLimitationId)
        {
            var points = await GetPointsByMarkerLimitationIdAsync(markerLimitationId);
            await _markerLimitationPointsRepository.DeleteAsync(points);

        }
        #endregion
    }
}