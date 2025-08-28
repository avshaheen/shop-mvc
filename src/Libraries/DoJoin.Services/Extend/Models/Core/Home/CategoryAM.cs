namespace DoJoin.Services.Extend.Models.Core
{
    public partial record CategoryAM : BaseApiEntity
    {

        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string ThumbnailsAlt { get; set; }


    }
}