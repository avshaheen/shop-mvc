namespace DoJoin.Services.Extend.Models.Core.Wallet
{
    public partial record WalletTransactionAM
    {
        public string CreationTime { get; set; }

        public string ScheduleTime { get; set; }

        public string TransactionType { get; set; }

        public string Narration { get; set; }

        public string B2BOrderId { get; set; }

        public string ActivityName { get; set; }

        public string PackageName { get; set; }

        public string ReservationCode { get; set; }

        public double? CreditAmount { get; set; }

        public double? DebitAmount { get; set; }

        public double Balance { get; set; }

        public TopupReceiptStatus TopupStatus { get; set; }
    }
}