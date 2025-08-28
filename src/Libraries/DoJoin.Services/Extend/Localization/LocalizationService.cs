using DoJoin.Core.Domain.Localization;
using System.Text;
using System.Xml;

namespace DoJoin.Services.Localization;

/// <summary>
/// Provides information about localization
/// </summary>
public partial class LocalizationService : ILocalizationService
{

    #region utilities
    /// <summary>
    /// Delete a locale resource
    /// </summary>
    /// <param name="resourceName">Resource name</param>
    protected async Task DeletePluginLocaleResourceAsync(string resourceName)
    {

        foreach (var lang in await _languageService.GetAllLanguagesAsync(true))
        {
            var lsr = await GetLocaleStringResourceByNameAsync(resourceName, lang.Id, false);
            if (lsr != null)
                await DeleteLocaleStringResourceAsync(lsr);
        }
    }
    protected virtual async Task<Language> DetectResourceCalture(string resourceFileName)
    {
        var CaltureName = await _workContext.GetWorkingLanguageAsync();

        var resFileName = _fileProvider.MapPath(resourceFileName);
        var xmlResources = File.ReadAllText(resFileName);

        using var streamReader = new StreamReader(resFileName, Encoding.UTF8);

        using (var xmlReader = XmlReader.Create(streamReader))
            while (xmlReader.ReadToFollowing("Language"))
            {
                var lang = await _languageService.GetAllLanguagesAsync();
                var ResCaltureName = lang.Where(l => l.LanguageCulture == xmlReader.GetAttribute("CaltureName"));

                if (ResCaltureName.Any())
                    CaltureName = ResCaltureName.FirstOrDefault();
            }
        streamReader.Close();
        return CaltureName;
    }
    #endregion

    #region Methods
    public virtual async Task InstallResources(string resourceFileName)
    {
        var resFileName = _fileProvider.MapPath(resourceFileName);
        var xmlResources = File.ReadAllText(resFileName);

        using var streamReader = new StreamReader(resFileName, Encoding.UTF8);

        await ImportResourcesFromXmlAsync(await DetectResourceCalture(resourceFileName), streamReader);
    }

    /// <summary>
    /// Delete a locale resource by file path
    /// </summary>
    public virtual async Task UninstallResources(string resourceFileName)
    {
        var resFileName = _fileProvider.MapPath(resourceFileName);
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(resFileName);

        var nodes = xmlDoc.SelectNodes(@"//Language/LocaleResource");
        foreach (XmlNode node in nodes)
        {
            string resourceName = node.Attributes["Name"].InnerText.Trim();
            await DeletePluginLocaleResourceAsync(resourceName);
        }
    }
    #endregion
}