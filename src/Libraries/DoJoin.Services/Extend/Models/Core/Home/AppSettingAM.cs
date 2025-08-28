namespace DoJoin.Services.Extend.Models.Core
{
    public partial record AppSettingAM
    {
        public AppSettingAM()
        {

        }
        public bool UseCaptcha { get; set; } = false;
        public double PointToAedConversionRate { get; set; }
        public int PointPerAedReward { get; set; }
        public string DojoinContactNumber { get; set; }
        public string DojoinWhatAppLink { get; set; }
        public DateTimeOffset TermDate { get; set; }
        public CurrencyModel[] Currencies { get; set; }
        public string AndroidCurrentVersion { get; set; }
        public string AndroidMinimumVersion { get; set; }
        public string[] AndroidExceptions { get; set; }
        public string AppleCurrentVersion { get; set; }
        public string AppleMinimumVersion { get; set; }
        public string[] AppleExceptions { get; set; }
        public double TabbyMinAmount { get; set; }
        public double TabbyMaxAmount { get; set; }
        public int NewUserPoint { get; set; }
        public int ActiveGateway { get; set; }
        public string StripePublicKey { get; set; }
        public bool ApplePayEnabled { get; set; }
        public int ConfirmTimeInMinutes { get; set; }
        public double B2BTopupGatewayFee { get; set; }
        public double BirthdayGiftAmount { get; set; }
        public int BirthdayGiftValidDays { get; set; }    
        public bool IsTabbyEnabled { get; set; }    
        public bool IsTamaraEnabled { get; set; }    
        public string TamaraPublicKey { get; set; }    
        public bool GooglePayEnabled { get; set; }    
 
    }
}