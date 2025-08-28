using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Sitemap;

public partial record SitemapXmlModel : BaseDoJoinModel
{
    public string SitemapXmlPath { get; set; }
}