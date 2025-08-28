using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Home;
namespace DoJoin.Services.Extend.Models.Core
{
    public partial record HomeCollectionAM : BaseApiEntity
    {

        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public bool HasIndex { get; set; }
        public bool HasSchedulePromotion { get; set; }
        public string ThumbnailsAlt { get; set; }
        public HomeSectionRouteFor? RouteFor { get; set; }
        public string Url { get; set; }


    }
}
