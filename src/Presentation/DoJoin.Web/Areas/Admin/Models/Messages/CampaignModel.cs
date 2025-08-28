using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

/// <summary>
/// Represents a campaign model
/// </summary>
public partial record CampaignModel : BaseDoJoinEntityModel
{
    #region Ctor

    public CampaignModel()
    {
        AvailableStores = new List<SelectListItem>();
        AvailableCustomerRoles = new List<SelectListItem>();
        AvailableEmailAccounts = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.Subject")]
    public string Subject { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.Body")]
    public string Body { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.Store")]
    public int StoreId { get; set; }
    public IList<SelectListItem> AvailableStores { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.CustomerRole")]
    public int CustomerRoleId { get; set; }
    public IList<SelectListItem> AvailableCustomerRoles { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.DontSendBeforeDate")]
    [UIHint("DateTimeNullable")]
    public DateTime? DontSendBeforeDate { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.AllowedTokens")]
    public string AllowedTokens { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.EmailAccount")]
    public int EmailAccountId { get; set; }
    public IList<SelectListItem> AvailableEmailAccounts { get; set; }

    [DataType(DataType.EmailAddress)]
    [DoJoinResourceDisplayName("Admin.Promotions.Campaigns.Fields.TestEmail")]
    public string TestEmail { get; set; }

    #endregion
}