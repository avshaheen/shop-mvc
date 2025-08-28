using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents an online customer model
/// </summary>
public partial record OnlineCustomerModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.OnlineCustomers.Fields.CustomerInfo")]
    public string CustomerInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.OnlineCustomers.Fields.IPAddress")]
    public string LastIpAddress { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.OnlineCustomers.Fields.Location")]
    public string Location { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.OnlineCustomers.Fields.LastActivityDate")]
    public DateTime LastActivityDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.OnlineCustomers.Fields.LastVisitedPage")]
    public string LastVisitedPage { get; set; }

    #endregion
}