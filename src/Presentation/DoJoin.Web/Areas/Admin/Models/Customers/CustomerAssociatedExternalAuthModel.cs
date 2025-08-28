using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer associated external authentication model
/// </summary>
public partial record CustomerAssociatedExternalAuthModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.Customers.AssociatedExternalAuth.Fields.Email")]
    public string Email { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.AssociatedExternalAuth.Fields.ExternalIdentifier")]
    public string ExternalIdentifier { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.AssociatedExternalAuth.Fields.AuthMethodName")]
    public string AuthMethodName { get; set; }

    #endregion
}