namespace DoJoin.Services.Extend.Models.Core.Story
{
    public partial record StoryAM : BaseApiEntity
    {
        public DateTimeOffset CreationTime { get; set; }

        public string Title { get; set; }

        public string ImageUrl { get; set; }

        public string VideoUrl { get; set; }

        public bool IsViewed { get; set; }
    }
}
