using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Home;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record PopUpAM : BaseApiEntity
    {
        public PopUpAM()
        {
            Attributes = new HomeAttributeAM();
        }
        public DateTimeOffset UpdateTime { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string WebImageUrl { get; set; }
        public string WebVideoUrl { get; set; }
        public string MobileImageUrl { get; set; }
        public string MobileVideoUrl { get; set; }
        public string ThumbnailsAlt { get; set; }
        public string Link { get; set; }
        public string ContentName { get; set; }
        public bool ShowButton { get; set; }
        public bool Explore { get; set; }
        public bool HasSchedulePromotion { get; set; }
        public HomeSectionRouteFor? RouteFor { get; set; }
        public int? ActivityId { get; set; }
        public int? CategoryId { get; set; }
        public int? CollectionId { get; set; }
        public int? ComboId { get; set; }
        public HomeAttributeAM Attributes { get; set; }

        public string Url
        {
            get
            {
                var _apiHelper = EngineContext.Current.Resolve<IApiHelper>();

                if (Explore == true)
                    return _apiHelper.GetExploreUrlAsync(new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{this.Id}" } }).Result;

                if (Link != null)
                    return Link.ToString();

                if (CategoryId != null)
                    return _apiHelper.GetCategorySeoSectionAsync(CategoryId.Value, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.List_Popup}" }, { LogType.RefName, $"{this.Id}" } }).Result.Url;


                if (ActivityId != null)
                {
                    if (this.HasSchedulePromotion)
                        return _apiHelper.GetActivitySeoSectionAsync(ActivityId.Value, new Dictionary<string, string> { { "promotion", "true" }, { LogType.Source, $"{(int)LogSource.Activity_Popup}" }, { LogType.RefName, $"{this.Id}" } }).Result.Url;
                    else
                        return _apiHelper.GetActivitySeoSectionAsync(ActivityId.Value, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.Activity_Popup}" }, { LogType.RefName, $"{this.Id}" } }).Result.Url;

                }


                if (ComboId != null)
                    return _apiHelper.GetComboSeoSectionAsync(ComboId.Value).Result.Url;

                if (CollectionId != null)
                    return _apiHelper.GetCollectionSeoSectionAsync(CollectionId.Value).Result.Url;

                return _apiHelper.GetHomePageUrlAsync().Result;
            }

        }
    }
}



