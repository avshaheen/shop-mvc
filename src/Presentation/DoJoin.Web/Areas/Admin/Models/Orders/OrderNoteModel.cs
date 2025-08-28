using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents an order note model
/// </summary>
public partial record OrderNoteModel : BaseDoJoinEntityModel
{
    #region Properties

    public int OrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.DisplayToCustomer")]
    public bool DisplayToCustomer { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.Note")]
    public string Note { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.Download")]
    public int DownloadId { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.Download")]
    public Guid DownloadGuid { get; set; }

    [DoJoinResourceDisplayName("Admin.Orders.OrderNotes.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}