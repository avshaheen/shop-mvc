using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a product model to add to the customer role 
/// </summary>
public partial record AddProductToCustomerRoleModel : BaseDoJoinEntityModel
{
    #region Properties

    public int AssociatedToProductId { get; set; }

    #endregion
}