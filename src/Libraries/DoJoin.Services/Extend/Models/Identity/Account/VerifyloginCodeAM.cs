namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record VerifyloginCodeAM
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public bool IncludeProfile { get; set; }
        public string DeviceId { get; set; }
        public string PushNotificationToken { get; set; }
    }
}
