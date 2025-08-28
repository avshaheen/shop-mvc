using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record RelatedActivityResultModel : BaseResultModel
    {
        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public string ThumbnailsAlt { get; set; }
        public string Url { get; set; }

        public double? Rate { get; set; }

        public int RatesCount { get; set; }

        public SeoSectionModel SeoSection { get; set; }

    }
}
