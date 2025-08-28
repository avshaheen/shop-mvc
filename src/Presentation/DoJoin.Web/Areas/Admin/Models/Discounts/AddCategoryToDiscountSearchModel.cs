using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a category search model to add to the discount
/// </summary>
public partial record AddCategoryToDiscountSearchModel : BaseSearchModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Categories.List.SearchCategoryName")]
    public string SearchCategoryName { get; set; }

    #endregion
}