using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a gift card model
/// </summary>
public partial record GiftCardModel : BaseDoJoinEntityModel
{
    #region Ctor

    public GiftCardModel()
    {
        GiftCardUsageHistorySearchModel = new GiftCardUsageHistorySearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.GiftCardType")]
    public int GiftCardTypeId { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.OrderId")]
    public int? PurchasedWithOrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.CustomOrderNumber")]
    public string PurchasedWithOrderNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.Amount")]
    public decimal Amount { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.Amount")]
    public string AmountStr { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.RemainingAmount")]
    public string RemainingAmountStr { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.IsGiftCardActivated")]
    public bool IsGiftCardActivated { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.GiftCardCouponCode")]
    public string GiftCardCouponCode { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.RecipientName")]
    public string RecipientName { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.RecipientEmail")]
    public string RecipientEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.SenderName")]
    public string SenderName { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.SenderEmail")]
    public string SenderEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.Message")]
    public string Message { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.IsRecipientNotified")]
    public bool IsRecipientNotified { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    public string PrimaryStoreCurrencyCode { get; set; }

    public GiftCardUsageHistorySearchModel GiftCardUsageHistorySearchModel { get; set; }

    #endregion
}