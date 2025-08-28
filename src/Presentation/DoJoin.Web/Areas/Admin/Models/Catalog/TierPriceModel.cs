using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a tier price model
/// </summary>
public partial record TierPriceModel : BaseDoJoinEntityModel
{
    #region Ctor

    public TierPriceModel()
    {
        AvailableStores = new List<SelectListItem>();
        AvailableCustomerRoles = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.TierPrices.Fields.CustomerRole")]
    public int CustomerRoleId { get; set; }

    public IList<SelectListItem> AvailableCustomerRoles { get; set; }

    public string CustomerRole { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.TierPrices.Fields.Store")]
    public int StoreId { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    public string Store { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.TierPrices.Fields.Quantity")]
    public int Quantity { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.TierPrices.Fields.Price")]
    public decimal Price { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.TierPrices.Fields.StartDateTimeUtc")]
    [UIHint("DateTimeNullable")]
    public DateTime? StartDateTimeUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.TierPrices.Fields.EndDateTimeUtc")]
    [UIHint("DateTimeNullable")]
    public DateTime? EndDateTimeUtc { get; set; }

    #endregion
}