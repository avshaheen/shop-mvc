using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a return request action model
/// </summary>
public partial record ReturnRequestActionModel : BaseDoJoinEntityModel, ILocalizedModel<ReturnRequestActionLocalizedModel>
{
    #region Ctor

    public ReturnRequestActionModel()
    {
        Locales = new List<ReturnRequestActionLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Order.ReturnRequestActions.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Order.ReturnRequestActions.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<ReturnRequestActionLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record ReturnRequestActionLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.Order.ReturnRequestActions.Name")]
    public string Name { get; set; }
}