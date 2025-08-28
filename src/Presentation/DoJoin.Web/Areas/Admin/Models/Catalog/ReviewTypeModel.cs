using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a review type model
/// </summary>
public partial record ReviewTypeModel : BaseDoJoinEntityModel, ILocalizedModel<ReviewTypeLocalizedModel>
{
    #region Ctor

    public ReviewTypeModel()
    {
        Locales = new List<ReviewTypeLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.Description")]
    public string Description { get; set; }

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.IsRequired")]
    public bool IsRequired { get; set; }

    [DoJoinResourceDisplayName("Admin.Settings.ReviewType.Fields.VisibleToAllCustomers")]
    public bool VisibleToAllCustomers { get; set; }

    public IList<ReviewTypeLocalizedModel> Locales { get; set; }

    #endregion
}