using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Blogs;

public partial record BlogPostYearModel : BaseDoJoinModel
{
    public BlogPostYearModel()
    {
        Months = new List<BlogPostMonthModel>();
    }
    public int Year { get; set; }
    public IList<BlogPostMonthModel> Months { get; set; }
}

public partial record BlogPostMonthModel : BaseDoJoinModel
{
    public int Month { get; set; }

    public int BlogPostCount { get; set; }
}