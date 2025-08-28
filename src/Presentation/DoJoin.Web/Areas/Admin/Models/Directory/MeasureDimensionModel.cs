using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Directory;

/// <summary>
/// Represents a measure dimension model
/// </summary>
public partial record MeasureDimensionModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Dimensions.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Dimensions.Fields.SystemKeyword")]
    public string SystemKeyword { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Dimensions.Fields.Ratio")]
    public decimal Ratio { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Dimensions.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Dimensions.Fields.IsPrimaryDimension")]
    public bool IsPrimaryDimension { get; set; }

    #endregion
}