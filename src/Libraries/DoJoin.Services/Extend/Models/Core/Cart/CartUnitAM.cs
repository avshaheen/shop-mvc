using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Core.Cart;

public partial record CartUnitAM : BaseApiEntity
{
    public CartUnitAM()
    {
        Customers = new List<UnitCustomerAM>();
    }
    public List<UnitCustomerAM> Customers { get; set; }
    public TypeEnum Type { get; set; }

    public string Name { get; set; }

    public int Step { get; set; }

    public int Quantity { get; set; }

    public double Price { get; set; }

    public double FinalPrice { get; set; }

    public double? B2BPrice { get; set; }
}