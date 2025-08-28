using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a cross-sell product model
/// </summary>
public partial record CrossSellProductModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ProductId2 { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.CrossSells.Fields.Product")]
    public string Product2Name { get; set; }

    #endregion
}