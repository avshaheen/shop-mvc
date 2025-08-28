using AutoMapper;
using DoJoin.Core.Infrastructure.Mapper;
using DoJoin.Plugin.Widgets.AllInOne.Domain;
using DoJoin.Plugin.Widgets.AllInOne.Models;

namespace DoJoin.Plugin.Widgets.AllInOne.Infrastructure
{
    public  class MapperConfiguration : Profile, IOrderedMapperProfile
    {
        public MapperConfiguration()
        {
            CreateMap<AllInOneObject, AllInOneModel>();
            CreateMap<AllInOneModel, AllInOneObject>();
        }
        public int Order => 0;
    }
}
