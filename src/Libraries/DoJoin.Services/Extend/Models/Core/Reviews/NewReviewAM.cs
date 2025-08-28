namespace DoJoin.Services.Extend.Models.Core.Reviews
{
    public partial record NewReviewAM
    {
        public string Text { get; set; }
        public int Rate { get; set; }
        public int OrderItemId { get; set; }
    }
}
