namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record RutwaProductDetailAM : BaseApiEntity
    {
        public int? ProductId { get; set; }

        public string CustomerType { get; set; }

        public string TicketType { get; set; }

        public int? TicketTypeId { get; set; }

        public string AdultTerms { get; set; }

        public string ChildTerms { get; set; }

        public string InfantTerms { get; set; }

        public int? AdultBookingEnabled { get; set; }

        public int? ChildBookingEnabled { get; set; }

        public int? InfantBookingEnabled { get; set; }

        public int? MaximumBookings { get; set; }
    }
}
