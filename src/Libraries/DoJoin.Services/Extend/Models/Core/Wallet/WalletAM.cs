namespace DoJoin.Services.Extend.Models.Core.Wallet
{
    public partial record WalletAM
    {
        public double WalletBalance { get; set; }

        public bool WalletDepositBlocked { get; set; }

        public bool WalletWithdrawBlocked { get; set; }

        public int PointBalance { get; set; }

        public bool CanCollectPoint { get; set; }

        public bool CanSpendPoint { get; set; }
    }
}

