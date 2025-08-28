using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a setting list model
/// </summary>
public partial record SettingListModel : BasePagedListModel<SettingModel>
{
}