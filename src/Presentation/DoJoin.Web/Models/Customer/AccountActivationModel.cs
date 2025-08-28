using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record AccountActivationModel : BaseDoJoinModel
{
    public string Result { get; set; }

    public string ReturnUrl { get; set; }
}