using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Core.Domain.Orders;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.ShoppingCart;

/// <summary>
/// Represents a shopping cart search model
/// </summary>
public partial record ShoppingCartSearchModel : BaseSearchModel
{
    #region Ctor

    public ShoppingCartSearchModel()
    {
        AvailableShoppingCartTypes = new List<SelectListItem>();
        ShoppingCartItemSearchModel = new ShoppingCartItemSearchModel();
        AvailableStores = new List<SelectListItem>();
        AvailableCountries = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ShoppingCartType.ShoppingCartType")]
    public ShoppingCartType ShoppingCartType { get; set; }

    [DoJoinResourceDisplayName("Admin.ShoppingCartType.StartDate")]
    [UIHint("DateNullable")]
    public DateTime? StartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.ShoppingCartType.EndDate")]
    [UIHint("DateNullable")]
    public DateTime? EndDate { get; set; }

    [DoJoinResourceDisplayName("Admin.ShoppingCartType.Product")]
    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.ShoppingCartType.BillingCountry")]
    public int BillingCountryId { get; set; }

    [DoJoinResourceDisplayName("Admin.ShoppingCartType.Store")]
    public int StoreId { get; set; }

    public IList<SelectListItem> AvailableShoppingCartTypes { get; set; }

    public ShoppingCartItemSearchModel ShoppingCartItemSearchModel { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    public IList<SelectListItem> AvailableCountries { get; set; }

    public bool HideStoresList { get; set; }

    #endregion
}