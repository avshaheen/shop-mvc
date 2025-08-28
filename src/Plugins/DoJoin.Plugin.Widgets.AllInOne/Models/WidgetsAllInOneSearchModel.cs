using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Mvc.ModelBinding;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.AllInOne.Models
{
    public record WidgetsAllInOneSearchModel : BaseSearchModel
    {
        public bool UnderWidgetPage { get; set; }
    }
}
