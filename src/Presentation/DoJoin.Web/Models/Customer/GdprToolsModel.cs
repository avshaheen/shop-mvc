using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record GdprToolsModel : BaseDoJoinModel
{
    public string Result { get; set; }
}