namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record TicketAM
    {
        public int OrderId { get; set; }

        public int OrderItemId { get; set; }

        public string FileUrl { get; set; }

        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string ImageUrl { get; set; }

        public DateTimeOffset Start { get; set; }

        public DateTimeOffset End { get; set; }

        public int? DurationInMinute { get; set; }

        public string TimeZone { get; set; }
    }
}
