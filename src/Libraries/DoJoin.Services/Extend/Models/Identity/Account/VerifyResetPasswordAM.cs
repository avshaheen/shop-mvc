namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record VerifyResetPasswordAM : VerifyCodeAM
    {
        public string NewPassword { get; set; }
    }
}
