using Schema.NET;

namespace DoJoin.Web.Extend.Models.Activities
{
    public partial record ExploreModel : BaseFrontResponseModel<ActivityAndComboResultModel>
    {
        public int CategoryId { get; set; }
        public int CollectionId { get; set; }
        public string PageType { get; set; }
        public BreadcrumbList BreadcrumbSchema { get; set; }

    }
}
