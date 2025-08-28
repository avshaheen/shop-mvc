using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Extend.Models.Order
{
    public record ApplePayCustomer : BaseDoJoinEntityModel
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Country { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

    }
}
