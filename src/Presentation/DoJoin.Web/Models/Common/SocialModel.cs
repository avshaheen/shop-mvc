using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record SocialModel : BaseDoJoinModel
{
    public string FacebookLink { get; set; }
    public string TwitterLink { get; set; }
    public string YoutubeLink { get; set; }
    public string InstagramLink { get; set; }
    public int WorkingLanguageId { get; set; }
    public bool NewsEnabled { get; set; }
}