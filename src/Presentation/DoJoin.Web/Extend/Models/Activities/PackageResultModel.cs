using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record PackageResultModel : BaseResultModel
    {
        public PackageResultModel()
        {
            Units = new List<UnitAM>();
            Options = new List<OptionAM>();
            Pickups = new List<PickupAM>();
            Requirements = new List<RequirementAM>();
        }
        public string Name { get; set; }

        public string Description { get; set; }

        public string UnitString { get; set; }

        public string UnitSelectionString { get; set; }

        public int Min { get; set; }

        public int? Max { get; set; }

        public int? Capacity { get; set; }

        public bool CustomerPickup { get; set; }

        public bool HasPackagePromotion { get; set; }

        public bool HasB2CInquiry { get; set; }

        public bool HasB2BInquiry { get; set; }

        public bool IncludeVat { get; set; }

        public string[] ImageUrls { get; set; }

        public string[] ThumbnailsAlts { get; set; }

        public List<UnitAM> Units { get; set; }

        public List<OptionAM> Options { get; set; }

        public List<PickupAM> Pickups { get; set; }
        public List<RequirementAM> Requirements{ get; set; }

        public int Points { get; set; }
        public string CashBack { get; set; }
        public bool HasExtraDiscount { get; set; }
        public double? ExtraDiscountAmount { get; set; }
        public float? ExtraDiscountPercentage { get; set; }
        public double? ExtraDiscountMaxAmount { get; set; }
        public string ExtraDiscountMessage { get; set; }

    }
}
