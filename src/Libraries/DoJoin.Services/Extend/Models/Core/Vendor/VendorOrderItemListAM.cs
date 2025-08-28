
namespace DoJoin.Services.Extend.Models.Core.Vendor
{
    public record VendorOrderItemListAM  : BaseApiEntity
    {
        public VendorOrderItemListAM()
        {
            List = new List<VendorOrderItemAM>();
        }
        public List<VendorOrderItemAM> List { get; set; }
        public int TotalCount { get; set; }
    }
}
