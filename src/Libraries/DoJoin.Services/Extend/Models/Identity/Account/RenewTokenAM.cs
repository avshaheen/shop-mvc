namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record RenewTokenAM
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string PushNotificationToken { get; set; }
        public bool IncludeClaims { get; set; }
        public bool IncludeProfile { get; set; }
    }
}

