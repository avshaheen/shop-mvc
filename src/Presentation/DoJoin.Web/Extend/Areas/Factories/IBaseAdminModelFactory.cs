using DoJoin.Core.Caching;
using DoJoin.Web.Framework.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DoJoin.Web.Areas.Admin.Factories;

/// <summary>
/// Represents the base model factory that implements a most common admin model factories methods
/// </summary>
public partial interface IBaseAdminModelFactory
{
    /// <summary>
    /// Get All Widget Zone as a List Items
    /// </summary>
    Task<List<SelectListItem>> GetWidgetZoneSelectListItems(string selectedWidgetZone = null);

}