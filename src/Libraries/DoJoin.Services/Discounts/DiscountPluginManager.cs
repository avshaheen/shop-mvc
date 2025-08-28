using DoJoin.Services.Customers;
using DoJoin.Services.Plugins;

namespace DoJoin.Services.Discounts;

/// <summary>
/// Represents a discount requirement plugin manager implementation
/// </summary>
public partial class DiscountPluginManager : PluginManager<IDiscountRequirementRule>, IDiscountPluginManager
{
    #region Ctor

    public DiscountPluginManager(ICustomerService customerService,
        IPluginService pluginService) : base(customerService, pluginService)
    {
    }

    #endregion
}