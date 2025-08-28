namespace DoJoin.Services.Extend.Models.Core
{
    public partial class HomeAttributeAM
    {
        public string buttonText { get; set; }
        public string buttonColor { get; set; }
        public string textPosition { get; set; }
        public string tileText { get; set; }
        public string tileTextColor { get; set; }
        public string backgroundColor { get; set; }
        public string ButtonTextColor { get; set; }
        public string SubtitleColor { get; set; }
        public string TitleColor { get; set; }
        public string backgroundAlpha { get; set; }
        public int WalletMinimumAmount { get; set; } = 50;
        public int walletAdditionAmount { get; set; } = 50;
    }
}