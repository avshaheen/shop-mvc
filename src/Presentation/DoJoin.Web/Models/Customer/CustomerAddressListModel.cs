using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.Customer;

public partial record CustomerAddressListModel : BaseDoJoinModel
{
    public CustomerAddressListModel()
    {
        Addresses = new List<AddressModel>();
    }

    public IList<AddressModel> Addresses { get; set; }
}