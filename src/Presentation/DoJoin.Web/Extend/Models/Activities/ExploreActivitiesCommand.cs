using DoJoin.Web.Framework.UI.Paging;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ExploreActivitiesCommand : BasePageableModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the price ('min-max' format)
        /// </summary>
        [FromQuery(Name = "q")]
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the price ('min-max' format)
        /// </summary>
        public string Price { get; set; }

        /// <summary>
        /// Gets or sets the city
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the time ('min-max' format)
        /// </summary>
        public string Time { get; set; }


        /// <summary>
        /// Gets or sets the date ('min-max' format)
        /// </summary>
        public string Date { get; set; }


        /// <summary>
        /// Gets or sets the duration ('from-to' format)
        /// </summary>
        public string Duration { get; set; }

        /// <summary>
        /// Gets or sets the promotion
        /// </summary>
        public bool Promotion { get; set; }

        /// <summary>
        /// Gets or sets the skipLog
        /// </summary>
        public bool SkipLog { get; set; } = true;

        /// <summary>
        /// Gets or sets the b2b
        /// </summary>
        public bool B2B { get; set; }

        /// <summary>
        /// Gets or sets the collection id
        /// </summary>
        [FromQuery(Name = "collid")]
        public int CollectionId { get; set; }

        /// <summary>
        /// Gets or sets the collection id
        /// </summary>
        [FromQuery(Name = "cid")]
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the manufacturer ids
        /// </summary>
        [FromQuery(Name = "cats")]
        public List<int> CategoryIds { get; set; }


        #endregion
    }
}
