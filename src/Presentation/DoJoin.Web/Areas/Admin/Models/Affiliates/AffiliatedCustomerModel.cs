using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Affiliates;

/// <summary>
/// Represents an affiliated customer model
/// </summary>
public partial record AffiliatedCustomerModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Affiliates.Customers.Name")]
    public string Name { get; set; }

    #endregion
}