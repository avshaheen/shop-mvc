using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record CustomerAvatarModel : BaseDoJoinModel
{
    public string AvatarUrl { get; set; }
}