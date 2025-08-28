namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record SeoDetailAM : BaseApiEntity
    {
        public string Url { get; set; }
        public string Slug { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool SeoActive { get; set; }
    }
}
