namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record UserSessionAM : BaseApiEntity
    {
        public bool IsCurrentDevice { get; set; }
        public string IpAddress { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Os { get; set; }
        public string OsVersion { get; set; }
        public string AppVersion { get; set; }
        public string Browser { get; set; }
        public DateTimeOffset LastUpdate { get; set; }
    }
}
