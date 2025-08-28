using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Directory;

/// <summary>
/// Represents a measure dimension list model
/// </summary>
public partial record MeasureDimensionListModel : BasePagedListModel<MeasureDimensionModel>
{
}