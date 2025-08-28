using DoJoin.Web.Areas.Admin.Models.Stores;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a store scope configuration model
/// </summary>
public partial record StoreScopeConfigurationModel : BaseDoJoinModel
{
    #region Ctor

    public StoreScopeConfigurationModel()
    {
        Stores = new List<StoreModel>();
    }

    #endregion

    #region Properties

    public int StoreId { get; set; }

    public IList<StoreModel> Stores { get; set; }

    #endregion
}