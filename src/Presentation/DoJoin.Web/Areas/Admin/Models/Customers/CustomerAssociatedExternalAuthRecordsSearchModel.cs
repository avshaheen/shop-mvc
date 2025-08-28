using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a associated external auth records search model
/// </summary>
public partial record CustomerAssociatedExternalAuthRecordsSearchModel : BaseSearchModel
{
    #region Properties

    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.AssociatedExternalAuth")]
    public IList<CustomerAssociatedExternalAuthModel> AssociatedExternalAuthRecords { get; set; } = new List<CustomerAssociatedExternalAuthModel>();

    #endregion
}