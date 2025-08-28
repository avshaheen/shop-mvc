using DoJoin.Services.Extend.Models.Core.Home;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record HomeSectionAM : BaseApiEntity
    {
        public HomeSectionAM()
        {
            Reviews = new List<HomeReviewAM>();
            Categories = new List<HomeCategoryAM>();
            Collections = new List<HomeCollectionAM>();
            Activities = new List<HomeActivityAM>();
            Sliders = new List<SlidersAM>();
            Combos = new List<HomeCombosAM>();
            Attributes = new HomeAttributeAM();
        }
        public HomeSectionTypes Type { get; set; }
        public HomeSectionRouteFor? RouteFor { get; set; }
        public int? CategoryId { get; set; }
        public int? CollectionId { get; set; }
        public int? ComboId { get; set; }
        public int? ActivityId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string ImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public string Link { get; set; }
        public HomeAttributeAM Attributes { get; set; }
        public string ThumbnailsAlt { get; set; }
        public string ContentName { get; set; }
        public bool ShowButton { get; set; }
        public bool Explore { get; set; }
        public bool HasSchedulePromotion { get; set; }
        public List<HomeReviewAM> Reviews { get; set; }
        public List<HomeCategoryAM> Categories { get; set; }
        public List<HomeCollectionAM> Collections { get; set; }
        public List<HomeActivityAM> Activities { get; set; }
        public List<SlidersAM> Sliders { get; set; }
        public List<HomeCombosAM> Combos { get; set; }
        public string Url { get; set; }

      
    }
}

