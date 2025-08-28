
namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record ApplePayCustomerAM
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Country { get; set; }

        public string City { get; set; }

        public string Address { get; set; }
    }
}