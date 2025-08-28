namespace DoJoin.Services.Extend.Models.Core.Wallet
{
    public partial record ChargeWalletResultAM
    {
        public int Amount { get; set; }
        public string PaymentLink { get; set; }
    }
}
