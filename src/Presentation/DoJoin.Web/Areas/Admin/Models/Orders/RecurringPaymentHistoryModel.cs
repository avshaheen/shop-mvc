using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a recurring payment history model
/// </summary>
public partial record RecurringPaymentHistoryModel : BaseDoJoinEntityModel
{
    #region Properties

    public int OrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.History.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    public int RecurringPaymentId { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.History.OrderStatus")]
    public string OrderStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.History.PaymentStatus")]
    public string PaymentStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.History.ShippingStatus")]
    public string ShippingStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.History.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}