namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record ChangePasswordAM
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
