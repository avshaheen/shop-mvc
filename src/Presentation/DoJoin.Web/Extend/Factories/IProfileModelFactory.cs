using DoJoin.Core.Domain.Customers;

namespace DoJoin.Web.Extend.Factories
{
    public interface IProfileModelFactory
    {
        Task<string> GetCustomerFullNameAsync(Customer customer);
    }

}