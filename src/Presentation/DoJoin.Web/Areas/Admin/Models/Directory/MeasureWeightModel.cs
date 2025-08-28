using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Directory;

/// <summary>
/// Represents a measure weight model
/// </summary>
public partial record MeasureWeightModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Weights.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Weights.Fields.SystemKeyword")]
    public string SystemKeyword { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Weights.Fields.Ratio")]
    public decimal Ratio { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Weights.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Measures.Weights.Fields.IsPrimaryWeight")]
    public bool IsPrimaryWeight { get; set; }

    #endregion
}