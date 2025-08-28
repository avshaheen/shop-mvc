namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BLoginAM
    {
        public int? CountryId { get; set; }
        public int? PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IncludeProfile { get; set; }
    }
}
