using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record LanguageModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public string FlagImageFileName { get; set; }
}