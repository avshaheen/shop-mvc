using DoJoin.Web.Areas.Admin.Models.Home;
using DoJoin.Web.Framework.Models.DataTables;

namespace DoJoin.Web.Areas.Admin.Factories;

/// <summary>
/// Represents the home models factory
/// </summary>
public partial interface IHomeModelFactory
{
    /// <summary>
    /// Prepare dashboard model
    /// </summary>
    /// <param name="model">Dashboard model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the dashboard model
    /// </returns>
    Task<DashboardModel> PrepareDashboardModelAsync(DashboardModel model);

    /// <summary>
    /// Prepare popular search term report model
    /// </summary>
    /// <param name="model">DataTables model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the dashboard model
    /// </returns>
    Task<DataTablesModel> PreparePopularSearchTermReportModelAsync(DataTablesModel model);


    /// <summary>
    /// Prepare latest orders model
    /// </summary>
    /// <param name="model">DataTables model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the dashboard model
    /// </returns>
    Task<DataTablesModel> PrepareLatestOrdersModelAsync(DataTablesModel model);

    /// <summary>
    /// Prepare dojoinWeb news model
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the dojoinWeb news model
    /// </returns>
    Task<DoJoinWebNewsModel> PrepareDoJoinWebNewsModelAsync();

    /// <summary>
    /// Prepare incomplete orders report model
    /// </summary>
    /// <param name="model">DataTables model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the dashboard model
    /// </returns>
    Task<DataTablesModel> PrepareOrderIncompleteModelAsync(DataTablesModel model);

    /// <summary>
    /// Prepare order average report model
    /// </summary>
    /// <param name="model">DataTables model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the dashboard model
    /// </returns>
    Task<DataTablesModel> PrepareOrderAverageModelAsync(DataTablesModel model);
}