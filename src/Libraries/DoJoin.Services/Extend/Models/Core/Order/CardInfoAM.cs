
namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record CardInfoAM
    {
        public string CardId { get; set; }

        public string LastFour { get; set; }

        public int? ExpireMonth { get; set; }

        public int? ExpireYear { get; set; }
    }
}
