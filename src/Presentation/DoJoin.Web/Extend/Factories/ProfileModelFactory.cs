using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Common;
using DoJoin.Services.Extend.Models.Identity.Account;


namespace DoJoin.Web.Extend.Factories
{
    public class ProfileModelFactory : IProfileModelFactory
    {
        protected readonly IGenericAttributeService _genericAttributeService;



        public ProfileModelFactory(
            IGenericAttributeService genericAttributeService

            )
        {
            _genericAttributeService = genericAttributeService;

        }

        public async Task<string> GetCustomerFullNameAsync(Customer customer)
        {
            if (customer == null)
                return "";

            return (!string.IsNullOrEmpty(customer.FirstName) || !string.IsNullOrEmpty(customer.LastName)) ? $"{customer.FirstName} {customer.LastName}" : $"+{await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.CountryPhoneCode))}{customer.Phone}";


        }
    }

}