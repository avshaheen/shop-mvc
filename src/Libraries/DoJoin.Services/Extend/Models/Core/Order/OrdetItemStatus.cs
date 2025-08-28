namespace DoJoin.Services.Extend.Models.Core.Order
{
    public enum OrderItemStatus
    {
        Pending,
        NotConfirmed,
        Confirmed,
        Cancelled,
        Completed,
        Reserved // for emaar job to go for reservation
    }
}
