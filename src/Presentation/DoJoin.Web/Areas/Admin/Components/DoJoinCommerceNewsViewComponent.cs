using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Areas.Admin.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Areas.Admin.Components;

/// <summary>
/// Represents a view component that displays the dojoinWeb news
/// </summary>
public partial class DoJoinWebNewsViewComponent : DoJoinViewComponent
{
    #region Fields

    protected readonly IHomeModelFactory _homeModelFactory;

    #endregion

    #region Ctor

    public DoJoinWebNewsViewComponent(IHomeModelFactory homeModelFactory)
    {
        _homeModelFactory = homeModelFactory;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Invoke view component
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the view component result
    /// </returns>
    public async Task<IViewComponentResult> InvokeAsync()
    {
        try
        {
            //prepare model
            var model = await _homeModelFactory.PrepareDoJoinWebNewsModelAsync();

            return View(model);
        }
        catch
        {
            return Content(string.Empty);
        }
    }

    #endregion
}