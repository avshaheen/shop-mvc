using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record ProductOverviewModel : BaseDoJoinEntityModel
{
    public string CategoryName { get; set; }
    public int CategoryId { get; set; }

}