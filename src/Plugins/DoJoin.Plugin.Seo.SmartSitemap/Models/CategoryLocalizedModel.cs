namespace DoJoin.Plugin.Seo.SmartSitemap.Models
{
    public record CategoryLocalizedModel
    {

        public int CategoryId { get; set; }
        public string CategorySlug { get; set; }
        public DateTime? DateTimeUpdatedOn { get; set; }


    }
}