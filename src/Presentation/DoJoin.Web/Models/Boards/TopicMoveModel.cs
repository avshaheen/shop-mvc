using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Boards;

public partial record TopicMoveModel : BaseDoJoinEntityModel
{
    public TopicMoveModel()
    {
        ForumList = new List<SelectListItem>();
    }

    public int ForumSelected { get; set; }
    public string TopicSeName { get; set; }

    public IEnumerable<SelectListItem> ForumList { get; set; }
}