using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents distributed cache configuration model
/// </summary>
public partial record DistributedCacheConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.DistributedCacheType")]
    public SelectList DistributedCacheTypeValues { get; set; }
    public int DistributedCacheType { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.Enabled")]
    public bool Enabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.ConnectionString")]
    public string ConnectionString { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.SchemaName")]
    public string SchemaName { get; set; } = "dbo";

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.TableName")]
    public string TableName { get; set; } = "DistributedCache";

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.InstanceName")]
    public string InstanceName { get; protected set; } = string.Empty;

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.DistributedCache.PublishIntervalMs")]
    public int PublishIntervalMs { get; protected set; }

    #endregion
}