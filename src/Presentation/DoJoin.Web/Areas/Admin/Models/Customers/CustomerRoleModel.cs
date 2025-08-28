using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer role model
/// </summary>
public partial record CustomerRoleModel : BaseDoJoinEntityModel
{
    #region Ctor

    public CustomerRoleModel()
    {
        TaxDisplayTypeValues = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.FreeShipping")]
    public bool FreeShipping { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.TaxExempt")]
    public bool TaxExempt { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.Active")]
    public bool Active { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.IsSystemRole")]
    public bool IsSystemRole { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.SystemName")]
    public string SystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.EnablePasswordLifetime")]
    public bool EnablePasswordLifetime { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.OverrideTaxDisplayType")]
    public bool OverrideTaxDisplayType { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.DefaultTaxDisplayType")]
    public int DefaultTaxDisplayTypeId { get; set; }

    public IList<SelectListItem> TaxDisplayTypeValues { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.PurchasedWithProduct")]
    public int PurchasedWithProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.CustomerRoles.Fields.PurchasedWithProduct")]
    public string PurchasedWithProductName { get; set; }

    #endregion
}