namespace DoJoin.Services.Extend.Models.Core.Home
{
    public partial record CollectionSummaryAM : BaseApiEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public bool IsPrivate { get; set; }
        public bool HasIndex { get; set; }
        public bool HasSchedulePromotion { get; set; }
        public string ThumbnailsAlt { get; set; }
    }
}
