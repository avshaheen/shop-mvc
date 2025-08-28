namespace DoJoin.Services.Extend.Models.Core
{
    public partial record CurrencyModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string LocalizedCode { get; set; }
        public double ConversionRate { get; set; }
    }
}
