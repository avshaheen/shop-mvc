using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Core.Domain.Gdpr;
using DoJoin.Core.Domain.Orders;
using DoJoin.Core.Domain.Payments;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Core.Domain.Tax;
using DoJoin.Services;
using DoJoin.Services.Catalog;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Helpers;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Services.Messages;
using DoJoin.Services.Plugins;
using DoJoin.Services.Shipping;
using DoJoin.Services.Shipping.Date;
using DoJoin.Services.Stores;
using DoJoin.Services.Tax;
using DoJoin.Services.Topics;
using DoJoin.Services.Vendors;
using DoJoin.Web.Areas.Admin.Infrastructure.Cache;
using LogLevel = DoJoin.Core.Domain.Logging.LogLevel;
using DoJoin.Web.Framework.Infrastructure;

namespace DoJoin.Web.Areas.Admin.Factories;

/// <summary>
/// Represents the implementation of the base model factory that implements a most common admin model factories methods
/// </summary>
public partial class BaseAdminModelFactory : IBaseAdminModelFactory
{
    /// <summary>
    /// Get All Widget Zone as a List Items
    /// </summary>
    public virtual async Task<List<SelectListItem>> GetWidgetZoneSelectListItems(string selectedWidgetZone = null)
    {
        var ZoneList = new Dictionary<string, string>();

        var PublicWidgetZonesType = typeof(PublicWidgetZones).GetProperties();

        foreach (var prop in PublicWidgetZonesType)
        {
            ZoneList.Add(prop.Name.ToString(), prop.GetValue(typeof(PublicWidgetZones)).ToString());
        }

        var cachedList = await _staticCacheManager.GetAsync(new CacheKey(DoJoinModelCacheDefaults.PrefixModelKey + ".WidgetZones." + selectedWidgetZone), () =>
        {
            var result = ZoneList.Select(widgetZone => new SelectListItem
            {
                Text = _localizationService.GetResourceAsync(widgetZone.Value).Result,
                Value = widgetZone.Value,
                Selected = selectedWidgetZone != null && widgetZone.Value.Equals(selectedWidgetZone, StringComparison.OrdinalIgnoreCase)

            }).ToListAsync();
            return result;

        });


        return cachedList;
    }
}