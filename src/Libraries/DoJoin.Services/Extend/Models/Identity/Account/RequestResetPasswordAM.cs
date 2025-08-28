namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record RequestResetPasswordAM
    {
        public int CountryId { get; set; }
        public string PhoneNumber { get; set; }
        public string Captcha { get; set; }
    }
}
