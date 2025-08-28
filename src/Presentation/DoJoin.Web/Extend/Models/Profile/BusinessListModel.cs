using DoJoin.Web.Areas.Admin.Models.Customers;
using DoJoin.Web.Extend.Models.Profile;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Extend.Models.Profile
{
    /// <summary>
    /// Represents an online Business list model
    /// </summary>
    public partial record BusinessListModel : BasePagedListModel<BusinessOrderModel>
    {
    }
}