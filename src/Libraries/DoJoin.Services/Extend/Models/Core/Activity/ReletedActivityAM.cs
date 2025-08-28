namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ReletedActivityAM : BaseApiEntity
    {
        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public string ThumbnailsAlt { get; set; }

        public double? Rate { get; set; }

        public int RatesCount { get; set; }

    }
}
