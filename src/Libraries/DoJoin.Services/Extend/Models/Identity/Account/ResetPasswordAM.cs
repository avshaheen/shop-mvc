namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record ResetPasswordAM
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string NewPassword { get; set; }
    }
}
