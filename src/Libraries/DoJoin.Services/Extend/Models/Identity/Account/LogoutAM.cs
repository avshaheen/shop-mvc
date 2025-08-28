namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record LogoutAM
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public bool IgnoreDeviceNotFound { get; set; }
    }
}
