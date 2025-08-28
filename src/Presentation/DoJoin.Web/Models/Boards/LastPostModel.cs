using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Boards;

public partial record LastPostModel : BaseDoJoinModel
{
    public int Id { get; set; }
    public int ForumTopicId { get; set; }
    public string ForumTopicSeName { get; set; }
    public string ForumTopicSubject { get; set; }

    public int CustomerId { get; set; }
    public bool AllowViewingProfiles { get; set; }
    public string CustomerName { get; set; }

    public string PostCreatedOnStr { get; set; }

    public bool ShowTopic { get; set; }
}