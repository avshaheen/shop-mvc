using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer activity log model
/// </summary>
public partial record CustomerActivityLogModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.Customers.ActivityLog.ActivityLogType")]
    public string ActivityLogTypeName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.ActivityLog.Comment")]
    public string Comment { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.ActivityLog.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.ActivityLog.IpAddress")]
    public string IpAddress { get; set; }

    #endregion
}