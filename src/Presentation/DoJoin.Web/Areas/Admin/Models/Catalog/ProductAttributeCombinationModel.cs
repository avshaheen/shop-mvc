using System.ComponentModel.DataAnnotations;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product attribute combination model
/// </summary>
public partial record ProductAttributeCombinationModel : BaseDoJoinEntityModel
{
    #region Ctor

    public ProductAttributeCombinationModel()
    {
        ProductAttributes = new List<ProductAttributeModel>();
        ProductPictureModels = new List<ProductPictureModel>();
        Warnings = new List<string>();
        PictureIds = new List<int>();
    }

    #endregion

    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.Attributes")]
    public string AttributesXml { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.StockQuantity")]
    public int StockQuantity { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.AllowOutOfStockOrders")]
    public bool AllowOutOfStockOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.Sku")]
    public string Sku { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.ManufacturerPartNumber")]
    public string ManufacturerPartNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.Gtin")]
    public string Gtin { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.OverriddenPrice")]
    [UIHint("DecimalNullable")]
    public decimal? OverriddenPrice { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.NotifyAdminForQuantityBelow")]
    public int NotifyAdminForQuantityBelow { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.Pictures")]
    public IList<int> PictureIds { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.MinStockQuantity")]
    public int MinStockQuantity { get; set; }

    public string PictureThumbnailUrl { get; set; }

    public IList<ProductAttributeModel> ProductAttributes { get; set; }

    public IList<ProductPictureModel> ProductPictureModels { get; set; }

    public IList<string> Warnings { get; set; }

    #endregion

    #region Nested classes

    public partial record ProductAttributeModel : BaseDoJoinEntityModel
    {
        public ProductAttributeModel()
        {
            Values = new List<ProductAttributeValueModel>();
        }

        public int ProductAttributeId { get; set; }

        public string Name { get; set; }

        public string TextPrompt { get; set; }

        public bool IsRequired { get; set; }

        public AttributeControlType AttributeControlType { get; set; }

        public IList<ProductAttributeValueModel> Values { get; set; }
    }

    public partial record ProductAttributeValueModel : BaseDoJoinEntityModel
    {
        public string Name { get; set; }

        public bool IsPreSelected { get; set; }

        public string Checked { get; set; }
    }

    #endregion
}