using DoJoin.Services.Orders;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a bestseller brief search model
/// </summary>
public partial record BestsellerBriefSearchModel : BaseSearchModel
{
    #region Properties

    public OrderByEnum OrderBy { get; set; }

    #endregion
}