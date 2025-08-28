namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record UnitAM : BaseApiEntity
    {
        public UnitType Type { get; set; }

        public string Name { get; set; }

        public string Subtitle { get; set; }

        public double Price { get; set; }

        public double FinalPrice { get; set; }

        public double? B2BPrice { get; set; }

        public int Step { get; set; }

        public int? Min { get; set; }

        public int? Max { get; set; }
    }
}
