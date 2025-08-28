using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a discount search model
/// </summary>
public partial record DiscountSearchModel : BaseSearchModel
{
    #region Ctor

    public DiscountSearchModel()
    {
        AvailableActiveOptions = new List<SelectListItem>();
        AvailableDiscountTypes = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.List.SearchDiscountCouponCode")]
    public string SearchDiscountCouponCode { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.List.SearchDiscountName")]
    public string SearchDiscountName { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.List.SearchDiscountType")]
    public int SearchDiscountTypeId { get; set; }

    public IList<SelectListItem> AvailableDiscountTypes { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.List.SearchStartDate")]
    [UIHint("DateNullable")]
    public DateTime? SearchStartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.List.SearchEndDate")]
    [UIHint("DateNullable")]
    public DateTime? SearchEndDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.List.IsActive")]
    public int IsActiveId { get; set; }

    public IList<SelectListItem> AvailableActiveOptions { get; set; }

    #endregion
}