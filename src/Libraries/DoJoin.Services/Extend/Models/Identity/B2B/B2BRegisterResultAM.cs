using DoJoin.Services.Extend.Models.Identity.Account;

namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BRegisterResultAM
    {
        public B2BRegisterResultAM()
        {
            Otp = new OneTimeCodeAM();
        }
        public OneTimeCodeAM Otp { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public bool HasPassword { get; set; }
    }
}
