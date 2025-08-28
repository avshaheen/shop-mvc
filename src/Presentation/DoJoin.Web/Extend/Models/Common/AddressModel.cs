using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record AddressModel : BaseDoJoinEntityModel
{
    public string Latitude { get; set; }
    public string Longitude { get; set; }
}