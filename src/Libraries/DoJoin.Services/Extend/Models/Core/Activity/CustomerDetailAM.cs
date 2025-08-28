namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record CustomerDetailAM : BaseApiEntity
    {
        public string Value { get; set; }
        public RequirementMainType MainType { get; set; }
        public string RequirementName { get; set; }
    }
}
