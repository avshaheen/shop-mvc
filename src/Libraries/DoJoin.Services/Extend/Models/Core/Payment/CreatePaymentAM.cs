namespace DoJoin.Services.Extend.Models.Core.Payment
{
    public partial record CreatePaymentAM : RequestBodyModel
    {
        public bool IsTabby { get; set; }
        public bool IsTamara { get; set; }
        public string CardId { get; set; }

    }
}
