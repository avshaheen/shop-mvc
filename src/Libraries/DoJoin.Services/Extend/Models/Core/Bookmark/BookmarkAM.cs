namespace DoJoin.Services.Extend.Models.Core.Bookmark
{
    public partial record BookmarkAM
    {
 
        public int ActivityId { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public double? Rate { get; set; }

        public int RatesCount { get; set; }

    }
}
