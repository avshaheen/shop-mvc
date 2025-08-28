using DoJoin.Plugin.Widgets.AddressLocationMarker.Models;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Service;
using DoJoin.Web.Areas.Admin.Infrastructure.Mapper.Extensions;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Factories
{
    public partial class MarkerLimitationModelFactory : IMarkerLimitationModelFactory
    {
        private readonly IMarkerLimitationService _markerLimitationService;
        public MarkerLimitationModelFactory(IMarkerLimitationService markerLimitationService)
        {
            _markerLimitationService = markerLimitationService;
        }
        public async Task<List<MarkerLimitationModel>> PrepareMarkerLimitationListAsync()
        {
            var ListModel = new List<MarkerLimitationModel>();
            var AllLimitations = await _markerLimitationService.GetAllLimitationsAsync();
            foreach (var limitation in AllLimitations)
            {
                var model = limitation.ToModel<MarkerLimitationModel>();

                var MarkerLimitationPoints = await _markerLimitationService.GetPointsByMarkerLimitationIdAsync(limitation.Id);

                foreach (var point in MarkerLimitationPoints)
                {
                    model.Points.Add(new MarkerLimitationPointsModel()
                    {
                        Latitude = Convert.ToString(point.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                        Longitude = Convert.ToString(point.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))
                    }
                        );
                }

                ListModel.Add(model);
            }
            return ListModel;
        }

    }
}
