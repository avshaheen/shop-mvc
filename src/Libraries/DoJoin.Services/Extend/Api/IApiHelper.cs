using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Identity.Account;
using Microsoft.AspNetCore.Http;

namespace DoJoin.Services.Extend.Api
{
    public interface IApiHelper
    {
        Task<BaseResponseModel<T>> RestSharpAsync<T>(
       string baseUrl,
       string webServiceAddress,
       HttpMethod methodType,
       object body = null,
       bool IsCached = false,
       List<IFormFile> file = null,
       bool responseIsFile = false,
       int languageId = 0

       );
        Task<bool> SyncCustomerAsync(DoJoin.Core.Domain.Customers.Customer customer, UserProfileAM userProfileAM, bool singIn = false);

        Task LogOutCustomerAsync(DoJoin.Core.Domain.Customers.Customer customer);
        Task<string> GenerateUrlNameAsync(string str);
        Task SetTokensAsync(DoJoin.Core.Domain.Customers.Customer customer, ApplicationTokenAM applicationTokenModel);
        Task<string> RouteUrlAsync(int storeId = 0, string routeName = null, object routeValues = null);

        Task<SeoDetailAM> GetActivitySeoSectionAsync(int activityId = 0, Dictionary<string, string> routeValues = null);
        Task<SeoDetailAM> GetCategorySeoSectionAsync(int categoryId = 0, Dictionary<string, string> routeValues = null);
        Task<SeoDetailAM> GetComboSeoSectionAsync(int comboId = 0, Dictionary<string, string> routeValues = null);
        Task<SeoDetailAM> GetCollectionSeoSectionAsync(int collectionId = 0, Dictionary<string, string> routeValues = null);
        Task<string> GetExploreUrlAsync(Dictionary<string, string> routeValues = null);
        Task<string> GetHomePageUrlAsync(Dictionary<string, string> routeValues = null);
        Task<bool> IsLogedInAsync();

        Task<(string, string)> GetLatestSrcRefAsync();
        Task SetCurrentSrcRefAsync(string _src, string _ref);
    }
}