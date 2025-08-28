using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

public partial record SearchBoxModel : BaseDoJoinModel
{
    public bool AutoCompleteEnabled { get; set; }
    public bool ShowProductImagesInSearchAutoComplete { get; set; }
    public int SearchTermMinimumLength { get; set; }
    public bool ShowSearchBox { get; set; }
}