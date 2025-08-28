using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record AdminHeaderLinksModel : BaseDoJoinModel
{
    public string ImpersonatedCustomerName { get; set; }
    public bool IsCustomerImpersonated { get; set; }
    public bool DisplayAdminLink { get; set; }
    public string EditPageUrl { get; set; }
}