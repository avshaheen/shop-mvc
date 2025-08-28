using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Framework.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DoJoin.Web.Extend.Models.Profile
{
    /// <summary>
    /// Represents an Business search model
    /// </summary>
    public partial record BusinessSearchModel : BaseSearchModel
    {
        public BusinessSearchModel()
        {
            VendorActivitiyList = new List<SelectListItem>();
            AvailableOrderItemStatus = new List<SelectListItem>();
            SelectedOrderItemStatusIds = new List<int>();
        }
        public List<SelectListItem> VendorActivitiyList { get; set; }
        public List<SelectListItem> AvailableOrderItemStatus { get; set; }

        public int OrderNumber { get; set; }
        public string Date { get; set; }
        public string ScheduleDate { get; set; }
        public int ActivityId { get; set; }
        public string SortColumn { get; set; }
        public bool SortDesc { get; set; }
        public IList<int> SelectedOrderItemStatusIds { get; set; }
    }
}
