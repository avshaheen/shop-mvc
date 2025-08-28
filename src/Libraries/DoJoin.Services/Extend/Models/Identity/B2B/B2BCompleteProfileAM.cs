namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BCompleteProfileAM
    {
        public int UserId { get; set; }
        public string CompanyName { get; set; }
        public string Website { get; set; }
        public string Trn { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
