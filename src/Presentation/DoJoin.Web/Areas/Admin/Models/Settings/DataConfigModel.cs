using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

public partial record DataConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Data.ConnectionString")]
    public string ConnectionString { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Data.DataProvider")]
    public int DataProvider { get; set; }
    public SelectList DataProviderTypeValues { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Data.SQLCommandTimeout")]
    [UIHint("Int32Nullable")]
    public int? SQLCommandTimeout { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Data.WithNoLock")]
    public bool WithNoLock { get; set; }

    #endregion
}