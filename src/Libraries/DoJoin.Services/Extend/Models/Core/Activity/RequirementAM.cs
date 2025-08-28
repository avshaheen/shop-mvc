using System;

namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record RequirementAM : BaseApiEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public RequirementType Type { get; set; }
        public RequirementMainType MainType { get; set; }

        public string RegexPattern { get; set; }

        public bool OnlyLead { get; set; }

        public bool CanUseDefault { get; set; }

    }

    public enum RequirementType
    {
        Text = 0,
        File = 1,
        Number = 2
    }
    public enum RequirementMainType
    {
        FullName = 0,
        Weight = 1
    }

}
