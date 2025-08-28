using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Razor.TagHelpers;
using DoJoin.Web.Framework.UI;

namespace DoJoin.Web.Framework.TagHelpers.Shared;

/// <summary>
/// CSS bundling tag helper
/// </summary>
[HtmlTargetElement(LINK_TAG_NAME, Attributes = "[rel=stylesheet]")]
public partial class DoJoinLinkTagHelper : UrlResolutionTagHelper
{
    #region Constants

    protected const string LINK_TAG_NAME = "link";
    protected const string EXCLUDE_FROM_BUNDLE_ATTRIBUTE_NAME = "asp-exclude-from-bundle";
    protected const string HREF_ATTRIBUTE_NAME = "href";

    #endregion

    #region Fields
    protected readonly IDoJoinHtmlHelper _dojoinHtmlHelper;

    #endregion

    #region Ctor

    public DoJoinLinkTagHelper(HtmlEncoder htmlEncoder,
        IDoJoinHtmlHelper dojoinHtmlHelper,
        IUrlHelperFactory urlHelperFactory) : base(urlHelperFactory, htmlEncoder)
    {
        _dojoinHtmlHelper = dojoinHtmlHelper;
    }

    #endregion

    #region Methods

    public override Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(context);

        ArgumentNullException.ThrowIfNull(output);

        _dojoinHtmlHelper.AddCssFileParts(Href, string.Empty, ExcludeFromBundle);

        output.SuppressOutput();

        return Task.CompletedTask;
    }

    #endregion

    #region Properties

    /// <summary>
    /// A value indicating if a file should be excluded from the bundle
    /// </summary>
    [HtmlAttributeName(EXCLUDE_FROM_BUNDLE_ATTRIBUTE_NAME)]
    public bool ExcludeFromBundle { get; set; }

    /// <summary>
    /// Address of the linked resource
    /// </summary>
    [HtmlAttributeName(HREF_ATTRIBUTE_NAME)]
    public string Href { get; set; }

    #endregion
}