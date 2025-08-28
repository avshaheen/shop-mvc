using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Directory;

public partial record StateProvinceModel : BaseDoJoinModel
{
    public int id { get; set; }
    public string name { get; set; }
}