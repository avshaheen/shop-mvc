using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Seo.SmartSitemap.Models
{
    public record ConfigurationModel : BaseDoJoinModel
    {

        public int ActiveStoreScopeConfiguration { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.Enabled")]
        public bool Enabled { get; set; } 
        public bool Enabled_OverrideForStore { get; set; }  
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowProducts")]
        public bool ShowProducts { get; set; } 
        public bool ShowProducts_OverrideForStore { get; set; }   
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowProductCategories")]
        public bool ShowProductCategories { get; set; } 
        public bool ShowProductCategories_OverrideForStore { get; set; }        

        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowBlogPosts")]
        public bool ShowBlogPosts { get; set; } 
        public bool ShowBlogPosts_OverrideForStore { get; set; }

        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowNews")]
        public bool ShowNews { get; set; } 
        public bool ShowNews_OverrideForStore { get; set; }
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowTopics")]
        public bool ShowTopics { get; set; } 
        public bool ShowTopics_OverrideForStore { get; set; }     
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowBrands")]
        public bool ShowBrands { get; set; } 
        public bool ShowBrands_OverrideForStore { get; set; }       
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowActivities")]
        public bool ShowActivities { get; set; } 
        public bool ShowActivities_OverrideForStore { get; set; }  
        
        [DoJoinResourceDisplayName("DoJoin.Plugin.Seo.SmartSitemap.ShowActivitiesCategories")]
        public bool ShowActivitiesCategories { get; set; } 
        public bool ShowActivitiesCategories_OverrideForStore { get; set; }


    }
}