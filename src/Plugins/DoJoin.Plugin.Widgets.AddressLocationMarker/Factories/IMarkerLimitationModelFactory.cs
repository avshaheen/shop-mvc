using DoJoin.Plugin.Widgets.AddressLocationMarker.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Factories
{
    public partial interface IMarkerLimitationModelFactory
    {

       Task<List<MarkerLimitationModel>> PrepareMarkerLimitationListAsync();
    }
}
