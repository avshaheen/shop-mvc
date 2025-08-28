using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Logging;

/// <summary>
/// Represents a log model
/// </summary>
public partial record LogModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.LogLevel")]
    public string LogLevel { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.ShortMessage")]
    public string ShortMessage { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.FullMessage")]
    public string FullMessage { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.IPAddress")]
    public string IpAddress { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.Customer")]
    public int? CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.Customer")]
    public string CustomerEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.PageURL")]
    public string PageUrl { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.ReferrerURL")]
    public string ReferrerUrl { get; set; }

    [DoJoinResourceDisplayName("Admin.System.Log.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}