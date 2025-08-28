using DoJoin.Web.Framework.Mvc.Filters;

namespace DoJoin.Web.Framework.Controllers;

/// <summary>
/// Base controller for plugins
/// </summary>
[NotNullValidationMessage]
public abstract partial class BasePluginController : BaseController
{
}