using DoJoin.Services.Extend.Models.Core;

namespace DoJoin.Web.Extend.Models.Home
{
    public record D023001Model
    {
        public bool IsRegistered { get; set; }
        public string NewUserPointStr { get; set; }
        public string TotalBalanceStr{ get; set; }
        public decimal FilterPriceFromVal{ get; set; }
        public HomeSectionAM HomeSection { get; set; }

    }
}
