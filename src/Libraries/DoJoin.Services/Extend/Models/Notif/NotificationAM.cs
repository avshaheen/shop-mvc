namespace DoJoin.Services.Extend.Models.Notif
{
    public partial record NotificationAM
    {
        public DateTimeOffset CreationTime { get; set; }
        public int Reason { get; set; }
        public string Text { get; set; }
        public string ImageUrl { get; set; }
        public int? OrderId { get; set; }
        public int? OrderItemId { get; set; }
        public bool IsRead { get; set; }

    }
}
