using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record StoreThemeModel : BaseDoJoinModel
{
    public string Name { get; set; }
    public string Title { get; set; }
}