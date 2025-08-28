using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record ProductTagModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public string SeName { get; set; }

    public int ProductCount { get; set; }
}