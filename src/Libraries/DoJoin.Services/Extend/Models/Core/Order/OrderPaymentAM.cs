namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record OrderPaymentAM
    {
        public bool IsTabby { get; set; }
        public string CardId { get; set; }
    }
}
