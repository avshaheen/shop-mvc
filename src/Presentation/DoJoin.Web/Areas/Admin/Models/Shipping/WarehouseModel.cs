using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a warehouse model
/// </summary>
public partial record WarehouseModel : BaseDoJoinEntityModel
{
    #region Ctor

    public WarehouseModel()
    {
        Address = new AddressModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Warehouses.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Warehouses.Fields.AdminComment")]
    public string AdminComment { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Warehouses.Fields.Address")]
    public AddressModel Address { get; set; }

    #endregion
}