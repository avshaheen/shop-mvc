using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer address model
/// </summary>
public partial record CustomerAddressModel : BaseDoJoinModel
{
    #region Ctor

    public CustomerAddressModel()
    {
        Address = new AddressModel();
    }

    #endregion

    #region Properties

    public int CustomerId { get; set; }

    public AddressModel Address { get; set; }

    #endregion
}