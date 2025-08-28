using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Customer;

public partial record GdprConsentModel : BaseDoJoinEntityModel
{
    public string Message { get; set; }

    public bool IsRequired { get; set; }

    public string RequiredMessage { get; set; }

    public bool Accepted { get; set; }
}