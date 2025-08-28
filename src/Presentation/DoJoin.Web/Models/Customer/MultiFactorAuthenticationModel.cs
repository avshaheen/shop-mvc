using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Customer;

public partial record MultiFactorAuthenticationModel : BaseDoJoinModel
{
    public MultiFactorAuthenticationModel()
    {
        Providers = new List<MultiFactorAuthenticationProviderModel>();
    }

    [DoJoinResourceDisplayName("Account.MultiFactorAuthentication.Fields.IsEnabled")]
    public bool IsEnabled { get; set; }

    public List<MultiFactorAuthenticationProviderModel> Providers { get; set; }

    public string Message { get; set; }

}