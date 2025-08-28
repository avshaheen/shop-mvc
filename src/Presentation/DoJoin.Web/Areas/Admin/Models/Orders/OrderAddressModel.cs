using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

public partial record OrderAddressModel : BaseDoJoinModel
{
    #region Ctor

    public OrderAddressModel()
    {
        Address = new AddressModel();
    }

    #endregion

    #region Properties

    public int OrderId { get; set; }

    public AddressModel Address { get; set; }

    #endregion
}