using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record HomeReviewAM
    {
        public int ReviewId { get; set; }
        public DateTimeOffset CreationTime { get; set; }
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public string ActivityImageUrl { get; set; }
        public float ActivityRate { get; set; }
        public int ActivityRatesCount { get; set; }
        public string ActivityThumbnailsAlt { get; set; }
        public string UserAvatar { get; set; }
        public string UserName { get; set; }
        public int Rate { get; set; }
        public string Text { get; set; }

        public string Url { get; set; }

    }
}
