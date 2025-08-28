namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record NewUnitCustomerAM : RequestBodyModel
    {
        public NewUnitCustomerAM()
        {
            CustomerDetail = new List<NewCustomerDetailAM>();
        }
      public List<NewCustomerDetailAM> CustomerDetail {  get; set; }   
    }
}
