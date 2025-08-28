using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

/// <summary>
/// Represents an email account list model
/// </summary>
public partial record EmailAccountListModel : BasePagedListModel<EmailAccountModel>
{
}