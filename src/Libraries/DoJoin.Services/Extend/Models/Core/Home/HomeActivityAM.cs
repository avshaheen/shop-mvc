using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record HomeActivityAM : BaseApiEntity
    {
        public string Name { get; set; }
        public string Subtitle { get; set; }
        public string SquareImageUrl { get; set; }
        public string HorizontalImageUrl { get; set; }
        public string VerticalImageUrl { get; set; }
        public string ThumbnailsAlt { get; set; }
        public double? Price { get; set; }
        public double? FinalPrice { get; set; }
        public string PriceUnit { get; set; }
        public double? Rate { get; set; }
        public int RatesCount { get; set; }
        public int JoinedCount { get; set; }
        public string[] JoinedAvatars { get; set; }
        public string Url { get; set; }

    }
}
