using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a gift card search model
/// </summary>
public partial record GiftCardSearchModel : BaseSearchModel
{
    #region Ctor

    public GiftCardSearchModel()
    {
        ActivatedList = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.GiftCards.List.CouponCode")]
    public string CouponCode { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.List.RecipientName")]
    public string RecipientName { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.List.Activated")]
    public int ActivatedId { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.List.Activated")]
    public IList<SelectListItem> ActivatedList { get; set; }

    #endregion
}