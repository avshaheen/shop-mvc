using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a GDPR log (request) model
/// </summary>
public partial record GdprLogModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.GdprLog.Fields.CustomerInfo")]
    public string CustomerInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.GdprLog.Fields.RequestType")]
    public string RequestType { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.GdprLog.Fields.RequestDetails")]
    public string RequestDetails { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.GdprLog.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}