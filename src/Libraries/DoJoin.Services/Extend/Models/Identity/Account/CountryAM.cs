namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record CountryAM : BaseApiEntity
    {
        public string Name { get; set; }
        public string TwoLetterCode { get; set; }
        public string ThreeLetterCode { get; set; }
        public string PhoneCode { get; set; }
        public string[] LeadingPhoneCodes { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyCode { get; set; }
        public bool Hidden { get; set; }
    }
}
