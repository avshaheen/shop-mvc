using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Common;

/// <summary>
/// Represents a popular search term model
/// </summary>
public partial record PopularSearchTermModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.SearchTermReport.Keyword")]
    public string Keyword { get; set; }

    [DoJoinResourceDisplayName("Admin.SearchTermReport.Count")]
    public int Count { get; set; }

    #endregion
}