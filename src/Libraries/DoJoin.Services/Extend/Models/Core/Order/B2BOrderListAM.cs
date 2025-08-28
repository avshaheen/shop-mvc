
namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record B2BOrderListAM : BaseApiEntity
    {
        public B2BOrderListAM()
        {
            List = new List<B2BOrderAM>();
        }

        public List<B2BOrderAM> List { get; set; }

        public int TotalCount { get; set; }


    }
}
