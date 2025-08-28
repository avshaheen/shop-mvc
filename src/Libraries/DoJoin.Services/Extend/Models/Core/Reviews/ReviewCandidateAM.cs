namespace DoJoin.Services.Extend.Models.Core.Reviews
{
    public partial record ReviewCandidateAM
    {
        public int OrderItemId { get; set; }

        public string ActivityName { get; set; }

        public string ActivityImageUrl { get; set; }

        public string VendorName { get; set; }
    }
}
