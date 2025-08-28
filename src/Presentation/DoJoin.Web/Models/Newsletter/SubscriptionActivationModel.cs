using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Newsletter;

public partial record SubscriptionActivationModel : BaseDoJoinModel
{
    public string Result { get; set; }
}