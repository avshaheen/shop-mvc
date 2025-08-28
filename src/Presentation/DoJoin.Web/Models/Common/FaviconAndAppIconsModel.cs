using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record FaviconAndAppIconsModel : BaseDoJoinModel
{
    public string HeadCode { get; set; }
}