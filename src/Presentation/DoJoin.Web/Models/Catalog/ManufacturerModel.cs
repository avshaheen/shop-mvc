using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Media;

namespace DoJoin.Web.Models.Catalog;

public partial record ManufacturerModel : BaseDoJoinEntityModel
{
    public ManufacturerModel()
    {
        PictureModel = new PictureModel();
        FeaturedProducts = new List<ProductOverviewModel>();
        CatalogProductsModel = new CatalogProductsModel();
    }

    public string Name { get; set; }
    public string Description { get; set; }
    public string MetaKeywords { get; set; }
    public string MetaDescription { get; set; }
    public string MetaTitle { get; set; }
    public string SeName { get; set; }

    public PictureModel PictureModel { get; set; }

    public IList<ProductOverviewModel> FeaturedProducts { get; set; }

    public CatalogProductsModel CatalogProductsModel { get; set; }
}