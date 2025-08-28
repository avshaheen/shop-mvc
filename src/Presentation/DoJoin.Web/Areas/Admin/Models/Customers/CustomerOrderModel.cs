using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer order model
/// </summary>
public partial record CustomerOrderModel : BaseDoJoinEntityModel
{
    #region Properties

    public override int Id { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.OrderStatus")]
    public string OrderStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.OrderStatus")]
    public int OrderStatusId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.PaymentStatus")]
    public string PaymentStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.ShippingStatus")]
    public string ShippingStatus { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.OrderTotal")]
    public string OrderTotal { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.Store")]
    public string StoreName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.Orders.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}