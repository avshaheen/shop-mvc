using DocumentFormat.OpenXml.Office2010.PowerPoint;
using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public partial record ComboResultModel : BaseResultModel
    {
        public ComboResultModel()
        {
            Media = new List<MediaModel>();
            ComboActivities = new List<ComboActivitiesAM>();
        }
        public string Name { get; set; }

        public string Subtitle { get; set; }

        public bool IsActive { get; set; }

        public bool IsSoldout { get; set; }

        public bool ShowTabby { get; set; }
        public bool ShowTamara { get; set; }
        public double TamaraPrice { get; set; }
        public string TamaraPriceStr { get; set; }
        public string VerticalImageUrl { get; set; }

        public string HorizontalImageUrl { get; set; }

        public string SquareImageUrl { get; set; }

        public string ThumbnailsAlt { get; set; }

        public double? Price { get; set; }

        public double? FinalPrice { get; set; }

        public string UnitName { get; set; }

        public int? PointPerAedReward { get; set; }

        public double TabbyPrice { get; set; }
        public string TabbyPriceStr { get; set; }

        public string PriceValue { get; set; }

        public string FinalPriceValue { get; set; }

        public SeoSectionModel SeoSection { get; set; }

        public List<ComboActivitiesAM> ComboActivities { get; set; }

        public List<MediaModel> Media { get; set; }
        public bool IsLogined { get; set; }

    }
}


