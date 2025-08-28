using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record CategoryNavigationModel : BaseDoJoinModel
{
    public CategoryNavigationModel()
    {
        Categories = new List<CategorySimpleModel>();
    }

    public int CurrentCategoryId { get; set; }
    public List<CategorySimpleModel> Categories { get; set; }

    #region Nested classes

    public partial record CategoryLineModel : BaseDoJoinModel
    {
        public int CurrentCategoryId { get; set; }
        public CategorySimpleModel Category { get; set; }
    }

    #endregion
}