using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product review and review type mapping model
/// </summary>
public partial record ProductReviewReviewTypeMappingModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ProductReviewId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviewsExt.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviewsExt.Fields.Description")]
    public string Description { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviewsExt.Fields.VisibleToAllCustomers")]
    public bool VisibleToAllCustomers { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviewsExt.Fields.Rating")]
    public int Rating { get; set; }

    #endregion
}