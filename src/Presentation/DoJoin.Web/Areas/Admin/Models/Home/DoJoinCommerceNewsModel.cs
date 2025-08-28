using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Home;

/// <summary>
/// Represents a dojoinWeb news model
/// </summary>
public partial record DoJoinWebNewsModel : BaseDoJoinModel
{
    #region Ctor

    public DoJoinWebNewsModel()
    {
        Items = new List<DoJoinWebNewsDetailsModel>();
    }

    #endregion

    #region Properties

    public List<DoJoinWebNewsDetailsModel> Items { get; set; }

    public bool HasNewItems { get; set; }

    public bool HideAdvertisements { get; set; }

    #endregion
}