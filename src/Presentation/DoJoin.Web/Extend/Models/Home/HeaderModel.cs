using DoJoin.Services.Extend.Models.Core;

namespace DoJoin.Web.Extend.Models.Home
{
    public record HeaderModel
    {
        public HeaderModel()
        {
            Categories = new List<HomeCategoryAM>();
            Collections = new List<HomeCollectionAM>();
        }

        public List<HomeCategoryAM> Categories {  get; set; }
        public List<HomeCollectionAM> Collections {  get; set; }

        public bool IsLogedIn { get; set; }
        public string FullName { get; set; }
        public string TotalAssets { get; set; }
        public int AvailablePoints { get; set; }
        public string AvatarImage { get; set; }
        public bool IsVendor { get; set; }
        public string LanguageName { get; set; }
        public string CurrencyName { get; set; }
        public int CartBubbleNumber { get; set; }
        public int NotifBubbleNumber { get; set; }   
        public bool ShowCurrency { get; set; }   
        public bool ShowLanguage { get; set; }   
    
    }
}
