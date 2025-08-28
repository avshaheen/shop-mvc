
namespace DoJoin.Services.Extend.Models.Core.Reviews
{
    public partial record OwnReviewAM : BaseApiEntity
    {
        public int OrderItemId { get; set; }

        public DateTimeOffset CreationTime { get; set; }

        public double Rate { get; set; }

        public string Text { get; set; }

        public bool IsApproved { get; set; }
    }
}
