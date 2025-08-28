using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;
using LinqToDB.Tools;

namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ActivitySummeryAM : BaseApiEntity
    {

        public string Name { get; set; }
        public string Subtitle { get; set; }
        public string ImageUrl { get; set; }
        public string VerticalImageUrl { get; set; }
        public string ThumbnailsAlt { get; set; }
        public bool IsBookmarked { get; set; }
        public double? Price { get; set; }
        public double? FinalPrice { get; set; }
        public string PriceStr { get; set; }
        public string FinalPriceStr { get; set; }
        public string UnitName { get; set; }
        public double? Rate { get; set; }
        public int RatesCount { get; set; }
        public int JoinedCount { get; set; }
        public List<string> JoinedAvatars { get; set; }
        public string Url { get; set; }
        public DateTime LastEditTime { get; set; }
    }
}