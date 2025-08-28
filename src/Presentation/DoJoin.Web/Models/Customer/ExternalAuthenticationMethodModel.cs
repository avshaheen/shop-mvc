using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record ExternalAuthenticationMethodModel : BaseDoJoinModel
{
    public Type ViewComponent { get; set; }
}