namespace DoJoin.Web.Extend.Models
{
    public partial record SeoSectionModel : BaseResultModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool SeoActive { get; set; }
        public string Url { get; set; }
    }
}
