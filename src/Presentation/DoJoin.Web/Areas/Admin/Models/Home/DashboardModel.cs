using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Home;

/// <summary>
/// Represents a dashboard model
/// </summary>
public partial record DashboardModel : BaseDoJoinModel
{
    #region Properties

    public bool IsLoggedInAsVendor { get; set; }

    #endregion
}