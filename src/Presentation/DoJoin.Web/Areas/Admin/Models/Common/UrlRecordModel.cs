using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Common;

/// <summary>
/// Represents an URL record model
/// </summary>
public partial record UrlRecordModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.SeNames.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SeNames.EntityId")]
    public int EntityId { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SeNames.EntityName")]
    public string EntityName { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SeNames.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SeNames.Language")]
    public string Language { get; set; }

    [DoJoinResourceDisplayName("Admin.System.SeNames.Details")]
    public string DetailsUrl { get; set; }

    #endregion
}