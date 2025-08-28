namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record PersonalInfoAM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? Gender { get; set; }
        public DateTimeOffset Birthdate { get; set; }
    }
}
