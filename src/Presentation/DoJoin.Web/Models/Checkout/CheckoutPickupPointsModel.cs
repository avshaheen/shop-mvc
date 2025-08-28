using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Checkout;

public partial record CheckoutPickupPointsModel : BaseDoJoinModel
{
    public CheckoutPickupPointsModel()
    {
        Warnings = new List<string>();
        PickupPoints = new List<CheckoutPickupPointModel>();
    }

    public IList<string> Warnings { get; set; }

    public IList<CheckoutPickupPointModel> PickupPoints { get; set; }
    public bool AllowPickupInStore { get; set; }
    public bool PickupInStore { get; set; }
    public bool PickupInStoreOnly { get; set; }
    public bool DisplayPickupPointsOnMap { get; set; }
    public string GoogleMapsApiKey { get; set; }
}