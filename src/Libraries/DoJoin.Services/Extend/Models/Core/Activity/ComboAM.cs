using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;

namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ComboAM : BaseApiEntity
    {
        public ComboAM()
        {
            Media = new List<MediaAM>();
            ComboActivities = new List<ComboActivitiesAM>();
        }
        public string Name { get; set; }

        public string Subtitle { get; set; }

        public bool IsActive { get; set; }

        public bool IsSoldout { get; set; }
        public string VerticalImageUrl { get; set; }

        public string HorizontalImageUrl { get; set; }

        public string SquareImageUrl { get; set; }

        public string ThumbnailsAlt { get; set; }

        public double? Price { get; set; }

        public double? FinalPrice { get; set; }

        public string UnitName { get; set; }

        public int? PointPerAedReward { get; set; }

        public string TabbyPrice { get; set; }

        public string PriceValue { get; set; }

        public string FinalPriceValue { get; set; }


        public List<ComboActivitiesAM> ComboActivities { get; set; }

        public List<MediaAM> Media { get; set; }

        public string Url
        {
            get
            {
                var _apiHelper = EngineContext.Current.Resolve<IApiHelper>();
                return _apiHelper.GetComboSeoSectionAsync(Id).Result.Url;


            }
        }

        public bool IsLogined { get; set; }
    }
}

