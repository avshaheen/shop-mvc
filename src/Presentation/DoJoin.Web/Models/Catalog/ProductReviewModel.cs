using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Catalog;

public partial record ProductReviewOverviewModel : BaseDoJoinModel
{
    public int ProductId { get; set; }

    public int RatingSum { get; set; }

    public int TotalReviews { get; set; }

    public bool AllowCustomerReviews { get; set; }

    public bool CanAddNewReview { get; set; }
    public bool CanCurrentCustomerLeaveReview { get; set; }
}

public partial record ProductReviewsModel : BaseDoJoinModel
{
    public ProductReviewsModel()
    {
        Items = new List<ProductReviewModel>();
        AddProductReview = new AddProductReviewModel();
        ReviewTypeList = new List<ReviewTypeModel>();
        AddAdditionalProductReviewList = new List<AddProductReviewReviewTypeMappingModel>();
    }

    public int ProductId { get; set; }

    public IList<ProductReviewModel> Items { get; set; }

    public AddProductReviewModel AddProductReview { get; set; }

    public IList<ReviewTypeModel> ReviewTypeList { get; set; }

    public IList<AddProductReviewReviewTypeMappingModel> AddAdditionalProductReviewList { get; set; }
}

public partial record ReviewTypeModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public string Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsRequired { get; set; }

    public bool VisibleToAllCustomers { get; set; }

    public double AverageRating { get; set; }
}

public partial record ProductReviewModel : BaseDoJoinEntityModel
{
    public ProductReviewModel()
    {
        AdditionalProductReviewList = new List<ProductReviewReviewTypeMappingModel>();
    }

    public int CustomerId { get; set; }

    public string CustomerAvatarUrl { get; set; }

    public string CustomerName { get; set; }

    public bool AllowViewingProfiles { get; set; }

    public string Title { get; set; }

    public string ReviewText { get; set; }

    public string ReplyText { get; set; }

    public int Rating { get; set; }

    public string WrittenOnStr { get; set; }

    public ProductReviewHelpfulnessModel Helpfulness { get; set; }

    public IList<ProductReviewReviewTypeMappingModel> AdditionalProductReviewList { get; set; }
}

public partial record ProductReviewHelpfulnessModel : BaseDoJoinModel
{
    public int ProductReviewId { get; set; }

    public int HelpfulYesTotal { get; set; }

    public int HelpfulNoTotal { get; set; }
}

public partial record AddProductReviewModel : BaseDoJoinModel
{
    [DoJoinResourceDisplayName("Reviews.Fields.Title")]
    public string Title { get; set; }

    [DoJoinResourceDisplayName("Reviews.Fields.ReviewText")]
    public string ReviewText { get; set; }

    [DoJoinResourceDisplayName("Reviews.Fields.Rating")]
    public int Rating { get; set; }

    public bool DisplayCaptcha { get; set; }

    public bool CanCurrentCustomerLeaveReview { get; set; }

    public bool CanAddNewReview { get; set; }
}

public partial record AddProductReviewReviewTypeMappingModel : BaseDoJoinEntityModel
{
    public int ProductReviewId { get; set; }

    public int ReviewTypeId { get; set; }

    public int Rating { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsRequired { get; set; }
}

public partial record ProductReviewReviewTypeMappingModel : BaseDoJoinEntityModel
{
    public int ProductReviewId { get; set; }

    public int ReviewTypeId { get; set; }

    public int Rating { get; set; }

    public string Name { get; set; }

    public bool VisibleToAllCustomers { get; set; }
}