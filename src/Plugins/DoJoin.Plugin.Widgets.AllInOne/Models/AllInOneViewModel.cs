using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Catalog;
using System.Collections.Generic;

namespace DoJoin.Plugin.Widgets.AllInOne.Models
{
    public partial record AllInOneViewModel : BaseDoJoinModel
    {
        public AllInOneViewModel()
        {
            ProductsList = new List<ProductOverviewModel>();
        }

        public string Title { get; set; }
        public string HtmlCode { get; set; }
        public string ViewName { get; set; }
        public PictureModel PictureModel { get; set; }
        public IList<ProductOverviewModel> ProductsList { get; set; }


    }
    public partial record PictureModel : BaseDoJoinModel
    {
        public string ImageUrl { get; set; }

        public string ThumbImageUrl { get; set; }

        public string FullSizeImageUrl { get; set; }

        public string Title { get; set; }

        public string AlternateText { get; set; }
    }
}
