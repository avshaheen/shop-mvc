using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer back in stock subscription model
/// </summary>
public partial record CustomerBackInStockSubscriptionModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Customers.Customers.BackInStockSubscriptions.Store")]
    public string StoreName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.BackInStockSubscriptions.Product")]
    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.BackInStockSubscriptions.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Customers.Customers.BackInStockSubscriptions.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}