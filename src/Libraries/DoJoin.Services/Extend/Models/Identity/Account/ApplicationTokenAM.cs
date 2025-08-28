namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record ApplicationTokenAM
    {
        public ApplicationTokenAM()
        {
            UserProfile = new UserProfileAM();
        }
        public string AccessToken { get; set; }
        public DateTimeOffset AccessTokenExpireTime { get; set; }
        public int AccessTokenExpireInMinute { get; set; }
        public string RefreshToken { get; set; }
        public DateTimeOffset RefreshTokenExpireTime { get; set; }
        public int RefreshTokenExpireInMonth { get; set; }
        public DateTimeOffset TermDate { get; set; }
        public UserProfileAM UserProfile { get; set; }
        public bool IsNewUser { get; set; }
        public string[] Claims { get; set; }
    }
}
