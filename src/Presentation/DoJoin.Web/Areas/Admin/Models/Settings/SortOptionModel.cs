using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a sort option model
/// </summary>
public partial record SortOptionModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Catalog.SortOptions.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Catalog.SortOptions.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Catalog.SortOptions.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}