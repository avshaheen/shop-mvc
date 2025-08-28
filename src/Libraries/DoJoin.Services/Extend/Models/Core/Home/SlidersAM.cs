using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Home;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record SlidersAM : BaseApiEntity
    {
        public int HomeSectionId { get; set; }
        public string ImageUrl { get; set; }
        public string ThumbnailsAlt { get; set; }
        public bool Explore { get; set; }
        public bool HasSchedulePromotion { get; set; }
        public HomeSectionRouteFor? RouteFor { get; set; }
        public int? CategoryId { get; set; }
        public int? CollectionId { get; set; }
        public int? ComboId { get; set; }
        public int? ActivityId { get; set; }
        public string Link { get; set; }
        public string ContentName { get; set; }
        public int Order { get; set; }

        public string Url { get; set; }

    }
}
