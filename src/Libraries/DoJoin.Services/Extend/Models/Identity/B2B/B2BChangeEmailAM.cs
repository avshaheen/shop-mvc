namespace DoJoin.Services.Extend.Models.Identity.B2B
{
    public partial record B2BChangeEmailAM
    {
        public int UserId { get; set; }
        public string Email { get; set; }
    }
}
