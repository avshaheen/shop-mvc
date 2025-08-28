namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record RatesDetailsAM
    {
        public int One { get; set; }
        public int Two { get; set; }
        public int Three { get; set; }
        public int Four { get; set; }
        public int Five { get; set; }
        public int ReviewsCount { get; set; }
        public int RatesCount { get; set; }
        public double? Rate { get; set; }
    }
}
