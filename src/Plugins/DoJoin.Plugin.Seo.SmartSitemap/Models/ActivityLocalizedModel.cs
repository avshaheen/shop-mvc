using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Seo.SmartSitemap.Models
{
    public record ActivityLocalizedModel
    {

        public int ActivityId { get; set; }
        public string ActivitySlug { get; set; }
        public DateTime DateTimeUpdatedOn { get; set; }


    }
}