using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record ProductsByTagModel : BaseDoJoinEntityModel
{
    public ProductsByTagModel()
    {
        CatalogProductsModel = new CatalogProductsModel();
    }

    public string TagName { get; set; }
    public string TagSeName { get; set; }

    public CatalogProductsModel CatalogProductsModel { get; set; }
}