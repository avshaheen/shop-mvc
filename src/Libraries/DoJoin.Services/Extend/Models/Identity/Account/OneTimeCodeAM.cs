namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record OneTimeCodeAM
    {
        public string Id { get; set; }
        public DateTimeOffset Expires { get; set; }
        public DateTimeOffset NextSendAgainTime { get; set; }
    }
}
