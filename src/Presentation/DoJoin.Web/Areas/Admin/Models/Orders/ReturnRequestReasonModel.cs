using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a return request reason model
/// </summary>
public partial record ReturnRequestReasonModel : BaseDoJoinEntityModel, ILocalizedModel<ReturnRequestReasonLocalizedModel>
{
    #region Ctor

    public ReturnRequestReasonModel()
    {
        Locales = new List<ReturnRequestReasonLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Order.ReturnRequestReasons.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Order.ReturnRequestReasons.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<ReturnRequestReasonLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record ReturnRequestReasonLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Order.ReturnRequestReasons.Name")]
    public string Name { get; set; }
}