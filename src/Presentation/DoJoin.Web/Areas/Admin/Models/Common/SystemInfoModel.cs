using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Common;

public partial record SystemInfoModel : BaseDoJoinModel
{
    public SystemInfoModel()
    {
        Headers = new List<HeaderModel>();
        LoadedAssemblies = new List<LoadedAssembly>();
    }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.ASPNETInfo")]
    public string AspNetInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.IsFullTrust")]
    public bool IsFullTrust { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.DoJoinVersion")]
    public string DoJoinVersion { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.OperatingSystem")]
    public string OperatingSystem { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.ServerLocalTime")]
    public DateTime ServerLocalTime { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.ServerTimeZone")]
    public string ServerTimeZone { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.UTCTime")]
    public DateTime UtcTime { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.CurrentUserTime")]
    public DateTime CurrentUserTime { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.CurrentStaticCacheManager")]
    public string CurrentStaticCacheManager { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.HTTPHOST")]
    public string HttpHost { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.Headers")]
    public IList<HeaderModel> Headers { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.LoadedAssemblies")]
    public IList<LoadedAssembly> LoadedAssemblies { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SystemInfo.AzureBlobStorageEnabled")]
    public bool AzureBlobStorageEnabled { get; set; }

    public partial record HeaderModel : BaseDoJoinModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public partial record LoadedAssembly : BaseDoJoinModel
    {
        public string FullName { get; set; }
        public string Location { get; set; }
        public bool IsDebug { get; set; }
        public DateTime? BuildDate { get; set; }
    }
}