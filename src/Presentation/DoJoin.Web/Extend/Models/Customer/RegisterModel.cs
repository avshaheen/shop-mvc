using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record RegisterModel : BaseDoJoinModel
{
    public string Latitude { get; set; }
    public string Longitude { get; set; }
}