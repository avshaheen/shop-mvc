using DoJoin.Core.Domain.Localization;

namespace DoJoin.Services.Localization;

/// <summary>
/// Language service interface
/// </summary>
public partial interface ILocalizationService
{
    Task InstallResources(string resourceFileName);
    Task UninstallResources(string resourceFileName);
}