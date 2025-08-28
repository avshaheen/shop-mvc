using LinqToDB.SqlQuery;

namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record NewCustomerDetailAM : RequestBodyModel
    {
      public string Value {  get; set; }   
      public RequirementMainType MainType {  get; set; }   
    }
}
