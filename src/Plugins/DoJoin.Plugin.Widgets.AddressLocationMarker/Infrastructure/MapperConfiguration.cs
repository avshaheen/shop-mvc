using AutoMapper;
using DoJoin.Core.Infrastructure.Mapper;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Models;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Infrastructure
{
    public  class MapperConfiguration : Profile, IOrderedMapperProfile
    {
        public MapperConfiguration()
        {
            CreateMap<MarkerLimitation, MarkerLimitationModel>()
                .ForMember(model => model.Points, options => options.Ignore())
                .ForMember(model => model.AvailableShippingMethods, options => options.Ignore());
            CreateMap<MarkerLimitationModel, MarkerLimitation>();      
    

        }
        public int Order => 0;
    }
}
