using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a delivery date model
/// </summary>
public partial record DeliveryDateModel : BaseDoJoinEntityModel, ILocalizedModel<DeliveryDateLocalizedModel>
{
    #region Ctor

    public DeliveryDateModel()
    {
        Locales = new List<DeliveryDateLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.DeliveryDates.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.DeliveryDates.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<DeliveryDateLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record DeliveryDateLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.DeliveryDates.Fields.Name")]
    public string Name { get; set; }
}