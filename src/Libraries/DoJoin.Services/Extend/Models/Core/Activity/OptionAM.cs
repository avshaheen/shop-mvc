namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record OptionAM : BaseApiEntity
    {
        public string Name { get; set; }

        public PackageOptionType Type { get; set; }

        public int? Limit { get; set; }

        public double Price { get; set; }

    }
}
