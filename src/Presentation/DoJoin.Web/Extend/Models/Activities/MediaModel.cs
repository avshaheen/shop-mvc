using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record MediaModel : BaseResultModel
    {
        public string Url { get; set; }
        public string Alt { get; set; }

    }
}
