using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public partial record ActivityAndComboResultModel : BaseResultModel
    {
        public ActivityAndComboResultModel()
        {
            Activities = new List<ActivitySummeryAM>();
            Combos = new List<ComboSummeryAM>();
            SeoSection = new SeoSectionModel();
        }

        public List<ActivitySummeryAM> Activities { get; set; }
        public List<ComboSummeryAM> Combos { get; set; }
        public SeoSectionModel SeoSection { get; set; }



    }
}


