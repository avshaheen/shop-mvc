using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Media;

public partial record PictureModel : BaseDoJoinEntityModel
{
    public string ImageUrl { get; set; }

    public string ThumbImageUrl { get; set; }

    public string FullSizeImageUrl { get; set; }

    public string Title { get; set; }

    public string AlternateText { get; set; }
}