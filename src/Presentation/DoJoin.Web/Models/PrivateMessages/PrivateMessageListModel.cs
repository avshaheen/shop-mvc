using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.PrivateMessages;

public partial record PrivateMessageListModel : BaseDoJoinModel
{
    public IList<PrivateMessageModel> Messages { get; set; }
    public PagerModel PagerModel { get; set; }
}