namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record AccountInformationAM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime Birthdate { get; set; }
    }
}
