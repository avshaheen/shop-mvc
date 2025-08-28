namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record RutwaProductAM : BaseApiEntity
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public string TicketTypeFormat { get; set; }

        public string Country { get; set; }

        public string City { get; set; }

        public string GroupName { get; set; }

        public int? GroupId { get; set; }

        public bool TimeSlot { get; set; }
    }
}
