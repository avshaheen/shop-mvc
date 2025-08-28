using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Vendors;

/// <summary>
/// Represents a vendor associated customer model
/// </summary>
public partial record VendorAssociatedCustomerModel : BaseDoJoinEntityModel
{
    #region Properties

    public string Email { get; set; }

    #endregion
}