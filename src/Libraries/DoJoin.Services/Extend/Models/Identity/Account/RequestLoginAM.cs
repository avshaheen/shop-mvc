namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record RequestLoginAM
    {
        public int CountryId { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public bool IncludeProfile { get; set; }
        public bool IncludeClaims { get; set; }
        public string DeviceId { get; set; }
        public string PushNotificationToken { get; set; }
        public string Captcha { get; set; }
    }
}
