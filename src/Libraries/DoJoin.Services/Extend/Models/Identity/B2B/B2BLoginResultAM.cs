using DoJoin.Services.Extend.Models.Identity.Account;

namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BLoginResultAM
    {
        public B2BLoginResultAM()
        {
            Tokens = new ApplicationTokenAM();
        }
        public AccountState AccountState { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public ApplicationTokenAM Tokens { get; set; }
    }
}
