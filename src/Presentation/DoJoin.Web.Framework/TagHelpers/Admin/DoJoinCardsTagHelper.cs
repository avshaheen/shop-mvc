using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace DoJoin.Web.Framework.TagHelpers.Admin;

/// <summary>
/// "dojoin-cards" tag helper
/// </summary>
[HtmlTargetElement("dojoin-cards", Attributes = ID_ATTRIBUTE_NAME)]
public partial class DoJoinCardsTagHelper : TagHelper
{
    #region Constants

    protected const string ID_ATTRIBUTE_NAME = "id";

    #endregion

    #region Properties

    /// <summary>
    /// ViewContext
    /// </summary>
    [HtmlAttributeNotBound]
    [ViewContext]
    public ViewContext ViewContext { get; set; }

    #endregion
}