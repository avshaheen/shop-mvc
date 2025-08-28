using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents an order search model
/// </summary>
public partial record OrderSearchModel : BaseSearchModel
{
    #region Ctor

    public OrderSearchModel()
    {
        AvailableOrderStatuses = new List<SelectListItem>();
        AvailablePaymentStatuses = new List<SelectListItem>();
        AvailableShippingStatuses = new List<SelectListItem>();
        AvailableStores = new List<SelectListItem>();
        AvailableVendors = new List<SelectListItem>();
        AvailableWarehouses = new List<SelectListItem>();
        AvailablePaymentMethods = new List<SelectListItem>();
        AvailableCountries = new List<SelectListItem>();
        OrderStatusIds = new List<int>();
        PaymentStatusIds = new List<int>();
        ShippingStatusIds = new List<int>();
        LicenseCheckModel = new();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Orders.List.StartDate")]
    [UIHint("DateNullable")]
    public DateTime? StartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.EndDate")]
    [UIHint("DateNullable")]
    public DateTime? EndDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.OrderStatus")]
    public IList<int> OrderStatusIds { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.PaymentStatus")]
    public IList<int> PaymentStatusIds { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.ShippingStatus")]
    public IList<int> ShippingStatusIds { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.PaymentMethod")]
    public string PaymentMethodSystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.Store")]
    public int StoreId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.Vendor")]
    public int VendorId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.Warehouse")]
    public int WarehouseId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.Product")]
    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.BillingEmail")]
    public string BillingEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.BillingPhone")]
    public string BillingPhone { get; set; }

    public bool BillingPhoneEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.BillingLastName")]
    public string BillingLastName { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.BillingCountry")]
    public int BillingCountryId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.OrderNotes")]
    public string OrderNotes { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.List.GoDirectlyToNumber")]
    public string GoDirectlyToCustomOrderNumber { get; set; }

    public bool IsLoggedInAsVendor { get; set; }

    public IList<SelectListItem> AvailableOrderStatuses { get; set; }

    public IList<SelectListItem> AvailablePaymentStatuses { get; set; }

    public IList<SelectListItem> AvailableShippingStatuses { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    public IList<SelectListItem> AvailableVendors { get; set; }

    public IList<SelectListItem> AvailableWarehouses { get; set; }

    public IList<SelectListItem> AvailablePaymentMethods { get; set; }

    public IList<SelectListItem> AvailableCountries { get; set; }

    public LicenseCheckModel LicenseCheckModel { get; set; }

    public bool HideStoresList { get; set; }

    #endregion
}