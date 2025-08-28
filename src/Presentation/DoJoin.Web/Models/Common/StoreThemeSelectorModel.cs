using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record StoreThemeSelectorModel : BaseDoJoinModel
{
    public StoreThemeSelectorModel()
    {
        AvailableStoreThemes = new List<StoreThemeModel>();
    }

    public IList<StoreThemeModel> AvailableStoreThemes { get; set; }

    public StoreThemeModel CurrentStoreTheme { get; set; }
}