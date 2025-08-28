namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record RequestPhoneNumberChangeAM
    {
        public int CountryId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
