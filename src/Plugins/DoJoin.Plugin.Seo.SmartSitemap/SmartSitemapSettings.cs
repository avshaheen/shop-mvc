using DoJoin.Core.Configuration;

namespace DoJoin.Plugin.Seo.SmartSitemap
{
    public class SmartSitemapSettings : ISettings
    {
        public bool Enabled { get; set; }
        public bool ShowProducts { get; set; }
        public bool ShowProductCategories { get; set; }
        public bool ShowBlogPosts { get; set; }
        public bool ShowNews { get; set; }
        public bool ShowTopics { get; set; }
        public bool ShowBrands { get; set; }
        public bool ShowActivities { get; set; }
        public bool ShowActivitiesCategories { get; set; }
    }
}