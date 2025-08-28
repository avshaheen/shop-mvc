namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record UnitCustomerAM : BaseApiEntity
    {
        public UnitCustomerAM()
        {
            CustomerDetail = new List<CustomerDetailAM>();
        }
      public List<CustomerDetailAM> CustomerDetail {  get; set; }   
    }
}
