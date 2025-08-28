namespace DoJoin.Services.Extend.Models.Identity.Account
{
    public partial record TabbyInfoAM
    {
        public string Email { get; set; }
        public bool EmailVerified { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        public string ShippingAddress { get; set; }
        public string Zip { get; set; }
    }
}
