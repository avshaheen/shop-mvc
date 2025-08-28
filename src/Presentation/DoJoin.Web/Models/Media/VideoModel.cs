using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Media;

public partial record VideoModel : BaseDoJoinModel
{
    public string VideoUrl { get; set; }

    public string Allow { get; set; }

    public int Width { get; set; }

    public int Height { get; set; }
}