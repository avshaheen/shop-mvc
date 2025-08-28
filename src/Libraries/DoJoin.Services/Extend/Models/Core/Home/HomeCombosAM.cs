using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record HomeCombosAM : BaseApiEntity
    {
        public string Name { get; set; }
        public string Subtitle { get; set; }
        public string SquareImageUrl { get; set; }
        public string HorizontalImageUrl { get; set; }
        public string VerticalImageUrl { get; set; }
        public double? Price { get; set; }
        public double? FinalPrice { get; set; }
        public string PriceUnit { get; set; }

        public string Url { get; set; }
        public string ThumbnailsAlt { get; set; }

    }
}
