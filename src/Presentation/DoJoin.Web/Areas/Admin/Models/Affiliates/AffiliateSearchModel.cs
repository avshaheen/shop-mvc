using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Affiliates;

/// <summary>
/// Represents an affiliate search model
/// </summary>
public partial record AffiliateSearchModel : BaseSearchModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Affiliates.List.SearchFirstName")]
    public string SearchFirstName { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.List.SearchLastName")]
    public string SearchLastName { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.List.SearchFriendlyUrlName")]
    public string SearchFriendlyUrlName { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.List.LoadOnlyWithOrders")]
    public bool LoadOnlyWithOrders { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.List.OrdersCreatedFromUtc")]
    [UIHint("DateNullable")]
    public DateTime? OrdersCreatedFromUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.Affiliates.List.OrdersCreatedToUtc")]
    [UIHint("DateNullable")]
    public DateTime? OrdersCreatedToUtc { get; set; }

    #endregion
}