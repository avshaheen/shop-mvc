using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Logging;

/// <summary>
/// Represents an activity log model
/// </summary>
public partial record ActivityLogModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLog.Fields.ActivityLogType")]
    public string ActivityLogTypeName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLog.Fields.Customer")]
    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLog.Fields.CustomerEmail")]
    [DataType(DataType.EmailAddress)]
    public string CustomerEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLog.Fields.Comment")]
    public string Comment { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLog.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLog.Fields.IpAddress")]
    public string IpAddress { get; set; }

    #endregion
}