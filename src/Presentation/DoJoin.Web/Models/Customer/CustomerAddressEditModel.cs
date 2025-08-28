using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.Customer;

public partial record CustomerAddressEditModel : BaseDoJoinModel
{
    public CustomerAddressEditModel()
    {
        Address = new AddressModel();
    }

    public AddressModel Address { get; set; }
}