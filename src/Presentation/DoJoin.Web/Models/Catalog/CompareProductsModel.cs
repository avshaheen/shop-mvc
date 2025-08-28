using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record CompareProductsModel : BaseDoJoinEntityModel
{
    public CompareProductsModel()
    {
        Products = new List<ProductOverviewModel>();
    }
    public IList<ProductOverviewModel> Products { get; set; }

    public bool IncludeShortDescriptionInCompareProducts { get; set; }
    public bool IncludeFullDescriptionInCompareProducts { get; set; }
}