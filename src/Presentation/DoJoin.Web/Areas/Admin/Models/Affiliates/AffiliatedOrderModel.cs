using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Affiliates;

/// <summary>
/// Represents an affiliated order model
/// </summary>
public partial record AffiliatedOrderModel : BaseDoJoinEntityModel
{
    #region Properties

    public override int Id { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.OrderStatus")]
    public string OrderStatus { get; set; }
    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.OrderStatus")]
    public int OrderStatusId { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.PaymentStatus")]
    public string PaymentStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.ShippingStatus")]
    public string ShippingStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.OrderTotal")]
    public string OrderTotal { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.Orders.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}