using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a return request model
/// </summary>
public partial record ReturnRequestModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.CustomNumber")]
    public string CustomNumber { get; set; }

    public int OrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.Customer")]
    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.Customer")]
    public string CustomerInfo { get; set; }

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.Product")]
    public string ProductName { get; set; }

    public string AttributeInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.Quantity")]
    public int Quantity { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.ReturnedQuantity")]
    public int ReturnedQuantity { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.ReasonForReturn")]
    public string ReasonForReturn { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.RequestedAction")]
    public string RequestedAction { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.CustomerComments")]
    public string CustomerComments { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.UploadedFile")]
    public Guid UploadedFileGuid { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.StaffNotes")]
    public string StaffNotes { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.Status")]
    public int ReturnRequestStatusId { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.Status")]
    public string ReturnRequestStatusStr { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}