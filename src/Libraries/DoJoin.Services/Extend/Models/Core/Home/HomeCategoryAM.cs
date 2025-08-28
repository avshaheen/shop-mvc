using DoJoin.Core.Infrastructure;
using DoJoin.Services.Extend.Api;
using LinqToDB.Tools;

namespace DoJoin.Services.Extend.Models.Core
{
    public partial record HomeCategoryAM : BaseApiEntity
    {

        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string ThumbnailsAlt { get; set; }
        public bool HasIndex { get; set; }
        public bool HasSchedulePromotion { get; set; }
        public string Url { get; set; }

    }
}