namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BInfoAM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? Gender { get; set; }
        public DateTimeOffset Birthdate { get; set; }
    }
}
