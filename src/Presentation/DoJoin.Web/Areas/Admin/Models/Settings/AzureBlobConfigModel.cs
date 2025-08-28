using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents Azure Blob storage configuration model
/// </summary>
public partial record AzureBlobConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.ConnectionString")]
    public string ConnectionString { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.ContainerName")]
    public string ContainerName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.EndPoint")]
    public string EndPoint { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.AppendContainerName")]
    public bool AppendContainerName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.StoreDataProtectionKeys")]
    public bool StoreDataProtectionKeys { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysContainerName")]
    public string DataProtectionKeysContainerName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysVaultId")]
    public string DataProtectionKeysVaultId { get; set; }

    #endregion
}