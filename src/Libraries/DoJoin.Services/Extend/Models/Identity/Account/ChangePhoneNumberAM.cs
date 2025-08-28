namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record ChangePhoneNumberAM
    {
        public int CountryId { get; set; }
        public int PhoneNumber { get; set; }
    }
}
