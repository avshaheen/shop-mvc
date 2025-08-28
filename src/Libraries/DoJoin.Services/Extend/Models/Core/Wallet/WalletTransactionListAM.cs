namespace DoJoin.Services.Extend.Models.Core.Wallet
{
    public partial record WalletTransactionListAM
    {
        public List<WalletTransactionAM> List { get; set; }

        public int TotalCount { get; set; }
    }
}
