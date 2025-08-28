using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Boards;

public partial record ForumGroupModel : BaseDoJoinModel
{
    public ForumGroupModel()
    {
        Forums = new List<ForumRowModel>();
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string SeName { get; set; }

    public IList<ForumRowModel> Forums { get; set; }
}