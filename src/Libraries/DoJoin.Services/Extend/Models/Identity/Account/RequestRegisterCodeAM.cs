namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record RequestRegisterCodeAM
    {
        public int CountryId { get; set; }
        public string PhoneNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Password { get; set; }
        public string Captcha { get; set; }
    }
}
