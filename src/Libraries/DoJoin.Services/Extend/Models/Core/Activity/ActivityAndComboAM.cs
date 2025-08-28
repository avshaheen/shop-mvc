namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ActivityAndComboAM : BaseApiEntity
    {
        public List<ActivitySummeryAM> Activities { get; set; }
        public List<ComboSummeryAM> Combos { get; set; }
    }
}
