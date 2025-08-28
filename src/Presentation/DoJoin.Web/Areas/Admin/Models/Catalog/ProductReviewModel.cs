using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product review model
/// </summary>
public partial record ProductReviewModel : BaseDoJoinEntityModel
{
    #region Ctor

    public ProductReviewModel()
    {
        ProductReviewReviewTypeMappingSearchModel = new ProductReviewReviewTypeMappingSearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Store")]
    public string StoreName { get; set; }
    public bool ShowStoreName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Product")]
    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Customer")]
    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Customer")]
    public string CustomerInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Title")]
    public string Title { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.ReviewText")]
    public string ReviewText { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.ReplyText")]
    public string ReplyText { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.Rating")]
    public int Rating { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.IsApproved")]
    public bool IsApproved { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductReviews.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    //vendor
    public bool IsLoggedInAsVendor { get; set; }

    public ProductReviewReviewTypeMappingSearchModel ProductReviewReviewTypeMappingSearchModel { get; set; }

    #endregion
}