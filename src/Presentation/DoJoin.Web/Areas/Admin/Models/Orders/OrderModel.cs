using System.ComponentModel.DataAnnotations;
using DoJoin.Core.Domain.Tax;
using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents an order model
/// </summary>
public partial record OrderModel : BaseDoJoinEntityModel
{
    #region Ctor

    public OrderModel()
    {
        CustomValues = new Dictionary<string, object>();
        TaxRates = new List<TaxRate>();
        GiftCards = new List<GiftCard>();
        Items = new List<OrderItemModel>();
        UsedDiscounts = new List<UsedDiscountModel>();
        OrderShipmentSearchModel = new OrderShipmentSearchModel();
        OrderNoteSearchModel = new OrderNoteSearchModel();
        BillingAddress = new AddressModel();
        ShippingAddress = new AddressModel();
        PickupAddress = new AddressModel();
    }

    #endregion

    #region Properties

    public bool IsLoggedInAsVendor { get; set; }

    //identifiers
    public override int Id { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderGuid")]
    public Guid OrderGuid { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    //store
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Store")]
    public string StoreName { get; set; }

    //customer info
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Customer")]
    public int CustomerId { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Customer")]
    public string CustomerInfo { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CustomerEmail")]
    public string CustomerEmail { get; set; }
    public string CustomerFullName { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CustomerIP")]
    public string CustomerIp { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.Fields.CustomValues")]
    public Dictionary<string, object> CustomValues { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.Fields.Affiliate")]
    public int AffiliateId { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Affiliate")]
    public string AffiliateName { get; set; }

    //Used discounts
    [DoJoinResourceDisplayName("Admin.Orders.Fields.UsedDiscounts")]
    public IList<UsedDiscountModel> UsedDiscounts { get; set; }

    //totals
    public bool AllowCustomersToSelectTaxDisplayType { get; set; }
    public TaxDisplayType TaxDisplayType { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderSubtotalInclTax")]
    public string OrderSubtotalInclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderSubtotalExclTax")]
    public string OrderSubtotalExclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderSubTotalDiscountInclTax")]
    public string OrderSubTotalDiscountInclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderSubTotalDiscountExclTax")]
    public string OrderSubTotalDiscountExclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderShippingInclTax")]
    public string OrderShippingInclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderShippingExclTax")]
    public string OrderShippingExclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PaymentMethodAdditionalFeeInclTax")]
    public string PaymentMethodAdditionalFeeInclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PaymentMethodAdditionalFeeExclTax")]
    public string PaymentMethodAdditionalFeeExclTax { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Tax")]
    public string Tax { get; set; }
    public IList<TaxRate> TaxRates { get; set; }
    public bool DisplayTax { get; set; }
    public bool DisplayTaxRates { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderTotalDiscount")]
    public string OrderTotalDiscount { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.RedeemedRewardPoints")]
    public int RedeemedRewardPoints { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.RedeemedRewardPoints")]
    public string RedeemedRewardPointsAmount { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderTotal")]
    public string OrderTotal { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.RefundedAmount")]
    public string RefundedAmount { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Profit")]
    public string Profit { get; set; }

    //edit totals
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderSubtotal")]
    public decimal OrderSubtotalInclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderSubtotal")]
    public decimal OrderSubtotalExclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderSubTotalDiscount")]
    public decimal OrderSubTotalDiscountInclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderSubTotalDiscount")]
    public decimal OrderSubTotalDiscountExclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderShipping")]
    public decimal OrderShippingInclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderShipping")]
    public decimal OrderShippingExclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.PaymentMethodAdditionalFee")]
    public decimal PaymentMethodAdditionalFeeInclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.PaymentMethodAdditionalFee")]
    public decimal PaymentMethodAdditionalFeeExclTaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.Tax")]
    public decimal TaxValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.TaxRates")]
    public string TaxRatesValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderTotalDiscount")]
    public decimal OrderTotalDiscountValue { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.Edit.OrderTotal")]
    public decimal OrderTotalValue { get; set; }

    //associated recurring payment id
    [DoJoinResourceDisplayName("Admin.Orders.Fields.RecurringPayment")]
    public int RecurringPaymentId { get; set; }

    //order status
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderStatus")]
    public string OrderStatus { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.OrderStatus")]
    public int OrderStatusId { get; set; }

    //payment info
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PaymentStatus")]
    public string PaymentStatus { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PaymentStatus")]
    public int PaymentStatusId { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PaymentMethod")]
    public string PaymentMethod { get; set; }

    //credit card info
    public bool AllowStoringCreditCardNumber { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CardType")]
    public string CardType { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CardName")]
    public string CardName { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CardNumber")]
    public string CardNumber { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CardCVV2")]
    public string CardCvv2 { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CardExpirationMonth")]
    public string CardExpirationMonth { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CardExpirationYear")]
    public string CardExpirationYear { get; set; }

    //misc payment info
    [DoJoinResourceDisplayName("Admin.Orders.Fields.AuthorizationTransactionID")]
    public string AuthorizationTransactionId { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CaptureTransactionID")]
    public string CaptureTransactionId { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.SubscriptionTransactionID")]
    public string SubscriptionTransactionId { get; set; }

    //shipping info
    public bool IsShippable { get; set; }
    public bool PickupInStore { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PickupAddress")]
    public AddressModel PickupAddress { get; set; }
    public string PickupAddressGoogleMapsUrl { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.ShippingStatus")]
    public string ShippingStatus { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.ShippingStatus")]
    public int ShippingStatusId { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.ShippingAddress")]
    public AddressModel ShippingAddress { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.ShippingMethod")]
    public string ShippingMethod { get; set; }
    public string ShippingAddressGoogleMapsUrl { get; set; }
    public bool CanAddNewShipments { get; set; }

    //billing info
    [DoJoinResourceDisplayName("Admin.Orders.Fields.BillingAddress")]
    public AddressModel BillingAddress { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.Fields.VatNumber")]
    public string VatNumber { get; set; }

    //gift cards
    public IList<GiftCard> GiftCards { get; set; }

    //items
    public bool HasDownloadableProducts { get; set; }
    public IList<OrderItemModel> Items { get; set; }

    //creation date
    [DoJoinResourceDisplayName("Admin.Orders.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    //checkout attributes
    public string CheckoutAttributeInfo { get; set; }

    //order notes
    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.DisplayToCustomer")]
    public bool AddOrderNoteDisplayToCustomer { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.Note")]
    public string AddOrderNoteMessage { get; set; }
    public bool AddOrderNoteHasDownload { get; set; }
    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.Download")]
    [UIHint("Download")]
    public int AddOrderNoteDownloadId { get; set; }

    //refund info
    [DoJoinResourceDisplayName("Admin.Orders.Fields.PartialRefund.AmountToRefund")]
    public decimal AmountToRefund { get; set; }
    public decimal MaxAmountToRefund { get; set; }
    public string PrimaryStoreCurrencyCode { get; set; }

    //workflow info
    public bool CanCancelOrder { get; set; }
    public bool CanCapture { get; set; }
    public bool CanMarkOrderAsPaid { get; set; }
    public bool CanRefund { get; set; }
    public bool CanRefundOffline { get; set; }
    public bool CanPartiallyRefund { get; set; }
    public bool CanPartiallyRefundOffline { get; set; }
    public bool CanVoid { get; set; }
    public bool CanVoidOffline { get; set; }

    public OrderShipmentSearchModel OrderShipmentSearchModel { get; set; }

    public OrderNoteSearchModel OrderNoteSearchModel { get; set; }

    #endregion

    #region Nested Classes

    public partial record TaxRate : BaseDoJoinModel
    {
        public string Rate { get; set; }
        public string Value { get; set; }
    }

    public partial record GiftCard : BaseDoJoinModel
    {
        [DoJoinResourceDisplayName("Admin.Orders.Fields.GiftCardInfo")]
        public string CouponCode { get; set; }
        public string Amount { get; set; }
    }

    public partial record UsedDiscountModel : BaseDoJoinModel
    {
        public int DiscountId { get; set; }
        public string DiscountName { get; set; }
    }

    #endregion
}

public partial record OrderAggreratorModel : BaseDoJoinModel
{
    //aggergator properties
    public string AggregatorProfit { get; set; }
    public string AggregatorShipping { get; set; }
    public string AggregatorTax { get; set; }
    public string AggregatorTotal { get; set; }
}