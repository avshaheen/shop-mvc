using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Core.Promotion;
namespace DoJoin.Web.Extend.Models.Account
{
    public partial record BalanceModel
    {
        public BalanceModel()
        {
            UserDiscount = new BaseFrontResponseModel<List<UserDiscountAM>>();
        }
        public BaseFrontResponseModel<List<UserDiscountAM>> UserDiscount { get; set; }
        public string WalletBalance { get; set; }
        public string PointBalance { get; set; }
        public string TotalAssets { get; set; }
        public int AvailablePoints { get; set; }
        public bool Success { get; set; }
    }
}
