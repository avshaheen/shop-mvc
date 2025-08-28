using DoJoin.Services.Extend.Models.Core;
using Schema.NET;

namespace DoJoin.Web.Extend.Models
{
    public record HomePageModel : BaseFrontResponseModel<List<HomeSectionAM>>
    {
        public bool IsRegistered { get; set; }
        public WebPage HomePageSchema {  get; set; }
    }
}
