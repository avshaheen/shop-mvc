using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a recurring payment model
/// </summary>
public partial record RecurringPaymentModel : BaseDoJoinEntityModel
{
    #region Ctor

    public RecurringPaymentModel()
    {
        RecurringPaymentHistorySearchModel = new RecurringPaymentHistorySearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.ID")]
    public override int Id { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.CycleLength")]
    public int CycleLength { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.CyclePeriod")]
    public int CyclePeriodId { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.CyclePeriod")]
    public string CyclePeriodStr { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.TotalCycles")]
    public int TotalCycles { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.StartDate")]
    public string StartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.NextPaymentDate")]
    public string NextPaymentDate { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.CyclesRemaining")]
    public int CyclesRemaining { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.InitialOrder")]
    public int InitialOrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.Customer")]
    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.Customer")]
    public string CustomerEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.RecurringPayments.Fields.PaymentType")]
    public string PaymentType { get; set; }

    public bool CanCancelRecurringPayment { get; set; }

    public bool LastPaymentFailed { get; set; }

    public RecurringPaymentHistorySearchModel RecurringPaymentHistorySearchModel { get; set; }

    #endregion
}