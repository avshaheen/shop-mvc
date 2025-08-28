namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record UserProfileAM : BaseApiEntity
    {
        public int CountryId { get; set; }
        public string CountryTwoLetterCode { get; set; }
        public string CountryPhoneCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Avatar { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string OperatorAvatar { get; set; }
        public string OperatorName { get; set; }
        public string VerifiedEmail { get; set; }
        public string UnverifiedEmail { get; set; }
        public string JoinDate { get; set; }
        public string ReferralCode { get; set; }
        public bool HasPassword { get; set; }
        public GenderEnum? Gender { get; set; }
        public DateTime? Birthdate { get; set; }
        public bool IsVendor { get; set; }
        public string CompanyName { get; set; }
        public string Website { get; set; }
        public string Trn { get; set; }
        public bool IsDefaultAvatar { get; set; }

        public string City { get; set; }
        public string Address { get; set; }
        public string Zip { get; set; }
    }
}