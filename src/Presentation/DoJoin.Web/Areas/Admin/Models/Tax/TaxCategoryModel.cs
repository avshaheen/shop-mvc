using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Tax;

/// <summary>
/// Represents a tax category model
/// </summary>
public partial record TaxCategoryModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Tax.Categories.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Tax.Categories.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}