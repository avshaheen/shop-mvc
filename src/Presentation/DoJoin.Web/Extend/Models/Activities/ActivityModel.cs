using Schema.NET;
namespace DoJoin.Web.Extend.Models.Activities
{
    public record ActivityModel : BaseFrontResponseModel<ActivityResultModel>
    {
        public Event ProductSchema { get; set; }
        public VideoObject VideoSchema { get; set; }
        public BreadcrumbList BreadcrumbSchema { get; set; }
    }

}
