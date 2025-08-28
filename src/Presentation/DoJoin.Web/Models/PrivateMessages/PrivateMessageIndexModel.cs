using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.PrivateMessages;

public partial record PrivateMessageIndexModel : BaseDoJoinModel
{
    public int InboxPage { get; set; }
    public int SentItemsPage { get; set; }
    public bool SentItemsTabSelected { get; set; }
}