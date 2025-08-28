using DocumentFormat.OpenXml.Office2010.PowerPoint;
using DoJoin.Services.Extend.Models.Core.Activity;
using System.Collections.Generic;

namespace DoJoin.Web.Extend.Models.Activities
{
    public partial record ActivityResultModel : BaseResultModel
    {
        public ActivityResultModel()
        {
            Sections = new List<ActivitySectionAM>();
            ExtraDiscounts = new List<ExtraDiscountAM>();
            RatesDetails = new RatesDetailsAM();
            SeoSection = new SeoSectionModel();
            Media = new List<MediaModel>();
        }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsSoldout { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public List<ActivitySectionAM> Sections { get; set; }
        public string VerticalImageUrl { get; set; }
        public string HorizontalImageUrl { get; set; }
        public string SquareImageUrl { get; set; }
        public string ThumbnailsAlt { get; set; }
        public List<string> MediaUrls { get; set; }
        public List<string> MediaAlts { get; set; }
        public bool PackageFirst { get; set; }
        public bool IsBookmarked { get; set; }
        public string VendorName { get; set; }
        public double? Price { get; set; }
        public double? FinalPrice { get; set; }
        public string PriceUnit { get; set; }
        public ConfirmationType ConfirmationType { get; set; }
        public string ConfirmationTypeString { get; set; }
        public int? DurationInMinute { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string TimeZone { get; set; }
        public List<string> Facilities { get; set; }
        public List<string> Inclusions { get; set; }
        public List<string> Exclusions { get; set; }
        public string CancellationPolicy { get; set; }
        public string ContactNumber { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? PointPerAedReward { get; set; }
        public int ExtraDiscountsCount { get; set; }
        public List<ExtraDiscountAM> ExtraDiscounts { get; set; }
        public RatesDetailsAM RatesDetails { get; set; }
        public bool ShowTabby { get; set; }
        public double TabbyPrice { get; set; }
        public string TabbyPriceStr { get; set; }
        public bool ShowTamara { get; set; }
        public double TamaraPrice { get; set; }
        public string TamaraPriceStr { get; set; }
        public int JoiningCount { get; set; }
        public List<string> JoiningAvatars { get; set; }
        public int JoinedCount { get; set; }
        public List<string> JoinedAvatars { get; set; }
        public bool HasInquiry { get; set; }
        public bool Refundable { get; set; }
        public string CategoryUrl { get; set; }
        public string PriceValue { get; set; }
        public string FinalPriceValue { get; set; }
        public SeoSectionModel SeoSection { get; set; }

        public bool IsLogined { get; set; }
        public List<MediaModel> Media { get; set; }
        public DateTime LastEditTime { get; set; }

    }
}


