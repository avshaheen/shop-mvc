using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Catalog;

public partial record SearchModel : BaseDoJoinModel
{
    public SearchModel()
    {
        AvailableCategories = new List<SelectListItem>();
        AvailableManufacturers = new List<SelectListItem>();
        AvailableVendors = new List<SelectListItem>();
        CatalogProductsModel = new CatalogProductsModel();
    }

    /// <summary>
    /// Query string
    /// </summary>
    [DoJoinResourceDisplayName("Search.SearchTerm")]
    public string q { get; set; }

    /// <summary>
    /// Category ID
    /// </summary>
    [DoJoinResourceDisplayName("Search.Category")]
    public int cid { get; set; }

    [DoJoinResourceDisplayName("Search.IncludeSubCategories")]
    public bool isc { get; set; }

    /// <summary>
    /// Manufacturer ID
    /// </summary>
    [DoJoinResourceDisplayName("Search.Manufacturer")]
    public int mid { get; set; }

    /// <summary>
    /// Vendor ID
    /// </summary>
    [DoJoinResourceDisplayName("Search.Vendor")]
    public int vid { get; set; }

    /// <summary>
    /// A value indicating whether to search in descriptions
    /// </summary>
    [DoJoinResourceDisplayName("Search.SearchInDescriptions")]
    public bool sid { get; set; }

    /// <summary>
    /// A value indicating whether "advanced search" is enabled
    /// </summary>
    [DoJoinResourceDisplayName("Search.AdvancedSearch")]
    public bool advs { get; set; }

    /// <summary>
    /// A value indicating whether "allow search by vendor" is enabled
    /// </summary>
    public bool asv { get; set; }

    public CatalogProductsModel CatalogProductsModel { get; set; }

    public IList<SelectListItem> AvailableCategories { get; set; }
    public IList<SelectListItem> AvailableManufacturers { get; set; }
    public IList<SelectListItem> AvailableVendors { get; set; }

    #region Nested classes

    public partial record CategoryModel : BaseDoJoinEntityModel
    {
        public string Breadcrumb { get; set; }
    }

    #endregion
}