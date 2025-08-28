using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record LogoModel : BaseDoJoinModel
{
    public string StoreName { get; set; }

    public string LogoPath { get; set; }
}