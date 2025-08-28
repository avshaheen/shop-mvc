using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Boards;

public partial record BoardsIndexModel : BaseDoJoinModel
{
    public BoardsIndexModel()
    {
        ForumGroups = new List<ForumGroupModel>();
    }

    public IList<ForumGroupModel> ForumGroups { get; set; }
}