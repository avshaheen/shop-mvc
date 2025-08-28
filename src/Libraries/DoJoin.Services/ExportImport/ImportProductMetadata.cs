using ClosedXML.Excel;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Localization;
using DoJoin.Services.ExportImport.Help;

namespace DoJoin.Services.ExportImport;

public partial class ImportProductMetadata
{
    public int EndRow { get; internal set; }

    public PropertyManager<Product, Language> Manager { get; internal set; }

    public IList<PropertyByName<Product, Language>> Properties { get; set; }

    public int CountProductsInFile => ProductsInFile.Count;

    public PropertyManager<ExportProductAttribute, Language> ProductAttributeManager { get; internal set; }

    public PropertyManager<ExportSpecificationAttribute, Language> SpecificationAttributeManager { get; internal set; }

    public IXLWorksheet DefaultWorksheet { get; set; }

    public List<IXLWorksheet> LocalizedWorksheets { get; set; }

    public int SkuCellNum { get; internal set; }

    public List<string> AllSku { get; set; }

    public List<int> ProductsInFile { get; set; }
}