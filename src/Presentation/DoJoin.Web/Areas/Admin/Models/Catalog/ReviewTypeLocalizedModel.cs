using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a review type localized model
/// </summary>
public partial record ReviewTypeLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.Description")]
    public string Description { get; set; }
}