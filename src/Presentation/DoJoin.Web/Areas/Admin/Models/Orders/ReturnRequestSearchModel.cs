using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a return request search model
/// </summary>
public partial record ReturnRequestSearchModel : BaseSearchModel
{
    #region Ctor

    public ReturnRequestSearchModel()
    {
        ReturnRequestStatusList = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ReturnRequests.SearchStartDate")]
    [UIHint("DateNullable")]
    public DateTime? StartDate { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.SearchEndDate")]
    [UIHint("DateNullable")]
    public DateTime? EndDate { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.SearchCustomNumber")]
    public string CustomNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.ReturnRequests.SearchReturnRequestStatus")]
    public int ReturnRequestStatusId { get; set; }

    public IList<SelectListItem> ReturnRequestStatusList { get; set; }

    #endregion
}