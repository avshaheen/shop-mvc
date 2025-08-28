using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Security;

/// <summary>
/// Represents a permission record model
/// </summary>
public partial record PermissionRecordModel : BaseDoJoinModel
{
    #region Properties

    public string Name { get; set; }

    public string SystemName { get; set; }

    #endregion
}