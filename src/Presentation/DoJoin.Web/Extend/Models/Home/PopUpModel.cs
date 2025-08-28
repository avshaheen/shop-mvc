using DoJoin.Services.Extend.Models.Core;

namespace DoJoin.Web.Extend.Models.Home
{
    public record PopUpModel : BaseFrontResponseModel<PopUpAM>
    {
        public PopUpModel()
        {
            SeoSection = new SeoSectionModel();
        }
        public SeoSectionModel SeoSection { get; set; }

    }
}
