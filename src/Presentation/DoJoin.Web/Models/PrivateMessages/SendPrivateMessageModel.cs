using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.PrivateMessages;

public partial record SendPrivateMessageModel : BaseDoJoinEntityModel
{
    public int ToCustomerId { get; set; }
    public string CustomerToName { get; set; }
    public bool AllowViewingToProfile { get; set; }

    public int ReplyToMessageId { get; set; }

    public string Subject { get; set; }

    public string Message { get; set; }
}