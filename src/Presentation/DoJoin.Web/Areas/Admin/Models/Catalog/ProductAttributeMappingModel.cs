using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product attribute mapping model
/// </summary>
public partial record ProductAttributeMappingModel : BaseDoJoinEntityModel, ILocalizedModel<ProductAttributeMappingLocalizedModel>
{
    #region Ctor

    public ProductAttributeMappingModel()
    {
        AvailableProductAttributes = new List<SelectListItem>();
        Locales = new List<ProductAttributeMappingLocalizedModel>();
        ConditionModel = new ProductAttributeConditionModel();
        ProductAttributeValueSearchModel = new ProductAttributeValueSearchModel();
    }

    #endregion

    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.Attribute")]
    public int ProductAttributeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.Attribute")]
    public string ProductAttribute { get; set; }

    public IList<SelectListItem> AvailableProductAttributes { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.TextPrompt")]
    public string TextPrompt { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.IsRequired")]
    public bool IsRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.AttributeControlType")]
    public int AttributeControlTypeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.AttributeControlType")]
    public string AttributeControlType { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    //validation fields
    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.MinLength")]
    [UIHint("Int32Nullable")]
    public int? ValidationMinLength { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.MaxLength")]
    [UIHint("Int32Nullable")]
    public int? ValidationMaxLength { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.FileAllowedExtensions")]
    public string ValidationFileAllowedExtensions { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.FileMaximumSize")]
    [UIHint("Int32Nullable")]
    public int? ValidationFileMaximumSize { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.DefaultValue")]
    public string DefaultValue { get; set; }

    public string ValidationRulesString { get; set; }

    //condition
    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Condition")]
    public bool ConditionAllowed { get; set; }

    public string ConditionString { get; set; }

    public ProductAttributeConditionModel ConditionModel { get; set; }

    public IList<ProductAttributeMappingLocalizedModel> Locales { get; set; }

    public ProductAttributeValueSearchModel ProductAttributeValueSearchModel { get; set; }

    #endregion
}

public partial record ProductAttributeMappingLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.Fields.TextPrompt")]
    public string TextPrompt { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.DefaultValue")]
    public string DefaultValue { get; set; }
}