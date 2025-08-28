using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record LanguageSelectorModel : BaseDoJoinModel
{
    public LanguageSelectorModel()
    {
        AvailableLanguages = new List<LanguageModel>();
    }

    public IList<LanguageModel> AvailableLanguages { get; set; }

    public int CurrentLanguageId { get; set; }

    public bool UseImages { get; set; }
}