using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Logging;

/// <summary>
/// Represents an activity log type model
/// </summary>
public partial record ActivityLogTypeModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLogType.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.ActivityLogType.Fields.Enabled")]
    public bool Enabled { get; set; }

    #endregion
}