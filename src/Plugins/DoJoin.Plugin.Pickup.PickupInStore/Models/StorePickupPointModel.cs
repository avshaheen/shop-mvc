using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Pickup.PickupInStore.Models;

public record StorePickupPointModel : BaseDoJoinEntityModel
{
    public StorePickupPointModel()
    {
        Address = new AddressModel();
        AvailableStores = new List<SelectListItem>();
    }

    public AddressModel Address { get; set; }

    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.Description")]
    public string Description { get; set; }

    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.PickupFee")]
    public decimal PickupFee { get; set; }

    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.OpeningHours")]
    public string OpeningHours { get; set; }

    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public List<SelectListItem> AvailableStores { get; set; }
    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.Store")]
    public int StoreId { get; set; }
    public string StoreName { get; set; }

    [DataType(DataType.Text)]
    [DisplayFormat(DataFormatString = "{0:F8}", ApplyFormatInEditMode = true)]
    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.Latitude")]
    public decimal? Latitude { get; set; }

    [DataType(DataType.Text)]
    [DisplayFormat(DataFormatString = "{0:F8}", ApplyFormatInEditMode = true)]
    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.Longitude")]
    public decimal? Longitude { get; set; }

    [UIHint("Int32Nullable")]
    [DoJoinResourceDisplayName("Plugins.Pickup.PickupInStore.Fields.TransitDays")]
    public int? TransitDays { get; set; }
}

public class AddressModel
{
    public AddressModel()
    {
        AvailableCountries = new List<SelectListItem>();
        AvailableStates = new List<SelectListItem>();
    }

    [DoJoinResourceDisplayName("Admin.Address.Fields.Country")]
    public int? CountryId { get; set; }
    public IList<SelectListItem> AvailableCountries { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.Fields.StateProvince")]
    public int? StateProvinceId { get; set; }
    public IList<SelectListItem> AvailableStates { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.Fields.County")]
    public string County { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.Fields.City")]
    public string City { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.Fields.Address1")]
    public string Address1 { get; set; }

    [DoJoinResourceDisplayName("Admin.Address.Fields.ZipPostalCode")]
    public string ZipPostalCode { get; set; }
}