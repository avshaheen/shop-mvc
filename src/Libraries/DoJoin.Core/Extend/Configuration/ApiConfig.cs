namespace DoJoin.Core.Configuration
{
    public partial class ApiConfig : IConfig
    {
        public string BaseUriCore { get; set; } = "https://core-beta.dojoin.com";
        public string BaseUriIdentity { get; set; } = "https://identity-beta.dojoin.com";
        public string BaseUriNotif { get; set; } = "https://notif-beta.dojoin.com";
        public string BaseUriCdn { get; set; } = "https://cdn-beta.dojoin.com";
    }
}
