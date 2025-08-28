using Azure.Core;
using DoJoin.Core;
using DoJoin.Core.Caching;
using DoJoin.Core.Configuration;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Seo;
using DoJoin.Core.Events;
using DoJoin.Core.Http;
using DoJoin.Services.Api;
using DoJoin.Services.Authentication;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Services.Security;
using DoJoin.Services.Seo;
using DoJoin.Services.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace DoJoin.Services.Extend.Api;

/// <summary>
/// Api helper class
/// </summary>
public class ApiHelper : IApiHelper
{
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly ILocalizationService _localizationService;
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly ILogger _logger;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly IEncryptionService _encryptionService;
    protected readonly IEventPublisher _eventPublisher;
    protected readonly ICustomerRegistrationService _customerRegistrationService;
    protected readonly ICustomerActivityService _customerActivityService;
    protected readonly IAuthenticationService _authenticationService;
    protected readonly IStoreService _storeService;
    protected readonly IUrlHelperFactory _urlHelperFactory;
    protected readonly IActionContextAccessor _actionContextAccessor;
    protected readonly IStoreContext _storeContext;
    protected readonly AppSettings _appSettings;
    protected readonly IUrlRecordService _urlRecordService;
    protected readonly SeoSettings _seoSettings;
    protected readonly IHttpClientFactory _httpClientFactory;
    protected readonly ILanguageService _languageService;
    protected readonly IHttpContextAccessor _httpContextAccessor;
    protected readonly CommonSettings _commonSettings;

    public ApiHelper(
        IStaticCacheManager staticCacheManager,
        ILocalizationService localizationService,
        IWorkContext workContext,
        ICustomerService customerService,
        ILogger logger,
        IGenericAttributeService genericAttributeService,
        IEncryptionService encryptionService,
        IEventPublisher eventPublisher,
        ICustomerRegistrationService customerRegistrationService,
        ICustomerActivityService customerActivityService,
        IAuthenticationService authenticationService,
        IStoreService storeService,
        IUrlHelperFactory urlHelperFactory,
        IActionContextAccessor actionContextAccessor,
        IStoreContext storeContext,
        AppSettings appSettings,
        IUrlRecordService urlRecordService,
        SeoSettings seoSettings,
        IHttpClientFactory httpClientFactory,
        ILanguageService languageService,
        IHttpContextAccessor httpContextAccessor,
        CommonSettings commonSettings
        )
    {
        _staticCacheManager = staticCacheManager;
        _localizationService = localizationService;
        _workContext = workContext;
        _customerService = customerService;
        _logger = logger;
        _genericAttributeService = genericAttributeService;
        _encryptionService = encryptionService;
        _eventPublisher = eventPublisher;
        _customerRegistrationService = customerRegistrationService;
        _customerActivityService = customerActivityService;
        _authenticationService = authenticationService;
        _storeService = storeService;
        _urlHelperFactory = urlHelperFactory;
        _actionContextAccessor = actionContextAccessor;
        _storeContext = storeContext;
        _appSettings = appSettings;
        _urlRecordService = urlRecordService;
        _seoSettings = seoSettings;
        _httpClientFactory = httpClientFactory;
        _languageService = languageService;
        _httpContextAccessor = httpContextAccessor;
        _commonSettings = commonSettings;
    }
    protected async Task<BaseResponseModel<T>> PrepareApiResponse<T>(
       string baseUrl,
       string webServiceAddress,
       HttpMethod methodType,
       bool addToken,
       object body,
       List<IFormFile> file,
       int languageId,
       bool responseIsFile = false
       )
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var token = await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.AccessToken));

        var language = await _languageService.GetLanguageByIdAsync(languageId);

        var client = _httpClientFactory.CreateClient(DoJoinHttpDefaults.DefaultHttpClient);

        // Create UriBuilder
        var uriBuilder = new UriBuilder($"{baseUrl}{webServiceAddress}");

        var query = System.Web.HttpUtility.ParseQueryString(uriBuilder.Query, encoding: Encoding.UTF8);


        if (!string.IsNullOrWhiteSpace(_httpContextAccessor.HttpContext?.Request?.Cookies["source"]))
            query.Add("source", _httpContextAccessor.HttpContext?.Request?.Cookies["source"]);

        if (!string.IsNullOrWhiteSpace(_httpContextAccessor.HttpContext?.Request?.Cookies["auth_token"]))
            query.Add("auth_token", _httpContextAccessor.HttpContext?.Request?.Cookies["auth_token"]);

        if (!string.IsNullOrWhiteSpace(_httpContextAccessor.HttpContext?.Request?.Cookies["comera_transaction_id"]))
            query.Add("comera_transaction_id", _httpContextAccessor.HttpContext?.Request?.Cookies["comera_transaction_id"]);

        uriBuilder.Query = query.ToString();
        var request = new HttpRequestMessage(methodType, uriBuilder.ToString());

        request.Headers.Add("accept", "application/json, text/plain, */*");
        request.Headers.Add("accept-language", language.UniqueSeoCode);

        if (!string.IsNullOrWhiteSpace(customer.LastIpAddress))
            request.Headers.Add("user-address", customer.LastIpAddress.Replace("127.0.0.1", "86.57.44.149"));


        try
        {
            var ueerAgent = _httpContextAccessor?.HttpContext!.Request?.Headers?.UserAgent;
            if (ueerAgent.HasValue && !string.IsNullOrEmpty(ueerAgent))
                if (!string.IsNullOrWhiteSpace(ueerAgent?[0]))
                    request.Headers.Add("User-Agent", ueerAgent?[0]);
        }
        catch
        {
            await _logger.WarningAsync($"Exeption on add user-Agent on gateway with {webServiceAddress} - Payload:{JsonConvert.SerializeObject(body)}", null, customer);

        };

        if (addToken)
            request.Headers.Add("authorization", $"Bearer {token}");

        if (body != null)
        {
            var bodySerialize = JsonConvert.SerializeObject(body);
            request.Content = new StringContent(bodySerialize, null, "application/json");
        }

        if (file != null)
        {
            var content = new MultipartFormDataContent();
            foreach (var item in file)
                content.Add(new StreamContent(item.OpenReadStream()), "file", item.FileName);

            request.Content = content;
        }

        var beforeTime = DateTime.UtcNow;
        var response = await client.SendAsync(request);
        string responseText;

        try
        {
             responseText = await response.Content.ReadAsStringAsync();
        }
        catch (Exception e)
        {
            throw new Exception(e.Message + $" - Failed to read Api data via {webServiceAddress} - Header:{JsonConvert.SerializeObject(request.Headers)} Payload:{JsonConvert.SerializeObject(body)}");
        }

        var afterTime = DateTime.UtcNow;
        var result = new BaseResponseModel<T>();

        //prevent the initial base exclusive for file response
        try
        {
            if (!responseIsFile)
                result = JsonConvert.DeserializeObject<BaseResponseModel<T>>(responseText);
            else
                result.Result = (T)Convert.ChangeType(await response.Content.ReadAsByteArrayAsync(), typeof(T));
        }
        catch (Exception e)
        {
            throw new Exception(e.Message + $"- Error on deserialize response text:{responseText}");
        }

        if (response.IsSuccessStatusCode)
        {
            if (_commonSettings.LogSuccessResponses)
            await _logger.InformationAsync($"Success response on gateway with {webServiceAddress} - Header:{JsonConvert.SerializeObject(request.Headers)} ResponseTime:{(afterTime - beforeTime).TotalMilliseconds.ToString("N0")} ms", null, customer);
        }
        else
            await _logger.ErrorAsync($"Error response code:{response.StatusCode} on gateway with {webServiceAddress} - Header:{JsonConvert.SerializeObject(request.Headers)}  Response: {responseText} Payload:{JsonConvert.SerializeObject(body)}", null, customer);

        result.Success = response.IsSuccessStatusCode;
        return result;

    }

    public virtual async Task<BaseResponseModel<T>> RestSharpAsync<T>(
        string baseUrl,
        string webServiceAddress,
        HttpMethod methodType,
        object body = null,
        bool IsCached = false,
        List<IFormFile> file = null,
         bool responseIsFile = false,
         int languageId = 0
        )
    {
        try
        {
            ArgumentNullException.ThrowIfNull(webServiceAddress);
            ArgumentNullException.ThrowIfNull(baseUrl);

            var customer = await _workContext.GetCurrentCustomerAsync();

            var addToken = await _customerService.IsRegisteredAsync(customer);
            var language = await _workContext.GetWorkingLanguageAsync();

            if (languageId > 0)
                language = await _languageService.GetLanguageByIdAsync(languageId);

            if (IsCached)
            {
                var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(DoJoinApiDefaults.ApiGatewayCacheKey, baseUrl, webServiceAddress, methodType, addToken, body, language.Id, responseIsFile);
                var casheResult = await _staticCacheManager.GetAsync(cacheKey, async () =>
                {
                    var response = await PrepareApiResponse<T>(baseUrl, webServiceAddress, methodType, addToken, body, file, language.Id, responseIsFile);

                    return response;
                });

                if (!casheResult.Success)
                    await _staticCacheManager.RemoveAsync(cacheKey);

                return casheResult;
            }
            else
            {
                var response = await PrepareApiResponse<T>(baseUrl, webServiceAddress, methodType, addToken, body, file, language.Id, responseIsFile);
                return response;
            };

        }
        catch (Exception ex)
        {
            if (body == null)
                await _logger.ErrorAsync($"Exception error on gateway with {webServiceAddress}", ex, await _workContext.GetCurrentCustomerAsync());
            else
                await _logger.ErrorAsync($"Exception error on gateway with {webServiceAddress} - body:{JsonConvert.SerializeObject(body)}", ex, await _workContext.GetCurrentCustomerAsync());

            return new BaseResponseModel<T>()
            {
                Success = false,
                Message = await _localizationService.GetResourceAsync("Common.ServerError"),
                Status = 1004

            };

        }
    }

    public virtual async Task<bool> SyncCustomerAsync(DoJoin.Core.Domain.Customers.Customer customer, UserProfileAM userProfile, bool singIn = false)
    {

        try
        {
            if (userProfile == null)
                throw new Exception("UserProfile Is null when calling SyncCustomerAsync");

            if (customer == null)
                throw new Exception("csutomer Is null when calling SyncCustomerAsync");


            //update customer profile

            customer.CountryId = userProfile.CountryId;
            customer.Phone = userProfile.PhoneNumber;
            customer.FirstName = userProfile.FirstName;
            customer.LastName = userProfile.LastName;
            customer.DateOfBirth = userProfile.Birthdate;
            customer.City = userProfile.City;
            customer.ZipPostalCode = userProfile.Zip;

            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.CountryTwoLetterCode), userProfile.CountryTwoLetterCode);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.CountryPhoneCode), userProfile.CountryPhoneCode);

            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.Avatar), userProfile.Avatar);

            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.OperatorAvatar), userProfile.OperatorAvatar);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.OperatorName), userProfile.OperatorName);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.VerifiedEmail), userProfile.VerifiedEmail);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.UnverifiedEmail), userProfile.UnverifiedEmail);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.JoinDate), userProfile.JoinDate);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.ReferralCode), userProfile.ReferralCode);
            await _genericAttributeService.SaveAttributeAsync<bool>(customer, nameof(ApplicationTokenAM.UserProfile.HasPassword), userProfile.HasPassword);
            await _genericAttributeService.SaveAttributeAsync<GenderEnum?>(customer, nameof(ApplicationTokenAM.UserProfile.Gender), userProfile.Gender);


            await _genericAttributeService.SaveAttributeAsync<bool>(customer, nameof(ApplicationTokenAM.UserProfile.IsVendor), userProfile.IsVendor);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.CompanyName), userProfile.CompanyName);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.Website), userProfile.Website);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.Trn), userProfile.Trn);
            await _genericAttributeService.SaveAttributeAsync<bool>(customer, nameof(ApplicationTokenAM.UserProfile.IsDefaultAvatar), userProfile.IsDefaultAvatar);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.Address), userProfile.Address);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.VerifiedEmail), userProfile.VerifiedEmail);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.UnverifiedEmail), userProfile.UnverifiedEmail);


            //remove from 'Guests' role            
            if (await _customerService.IsGuestAsync(customer))
            {
                var guestRole = await _customerService.GetCustomerRoleBySystemNameAsync(DoJoinCustomerDefaults.GuestsRoleName);
                await _customerService.RemoveCustomerRoleMappingAsync(customer, guestRole);

                //add to 'Registered' role
                var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(DoJoinCustomerDefaults.RegisteredRoleName) ?? throw new DoJoinException("'Registered' role could not be loaded");
                await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = customer.Id, CustomerRoleId = registeredRole.Id });

                var customerPassword = new CustomerPassword
                {
                    CustomerId = customer.Id,
                    PasswordFormat = PasswordFormat.Encrypted,
                    CreatedOnUtc = DateTime.UtcNow
                };

                await _customerService.InsertCustomerPasswordAsync(customerPassword);

                var saltKey = _encryptionService.CreateSaltKey(DoJoinCustomerServicesDefaults.PasswordSaltKeySize);
                customerPassword.PasswordSalt = saltKey;
                customerPassword.Password = _encryptionService.CreatePasswordHash("123456", saltKey, DoJoinCustomerServicesDefaults.DefaultHashedPasswordFormat);
            }


            var profileIdStr = userProfile.Id.ToString();
            customer.Username = profileIdStr;
            customer.Email = $"{profileIdStr}@dojoin.com";


            await _customerService.UpdateCustomerAsync(customer);

            if (singIn)
            {
                //reset attrs
                var oldSetDiscountCode = await _genericAttributeService.GetAttributeAsync<string>(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.DiscountCode);
                if (!string.IsNullOrWhiteSpace(oldSetDiscountCode))
                    await _genericAttributeService.SaveAttributeAsync<string>(customer, DoJoinCustomerDefaults.DiscountCode, oldSetDiscountCode);

                //raise event       
                await _eventPublisher.PublishAsync(new CustomerActivatedEvent(customer));
                await _customerRegistrationService.SignInCustomerAsync(customer, "", true);

                customer.CannotLoginUntilDateUtc = null;
                customer.RequireReLogin = false;
                customer.LastLoginDateUtc = DateTime.UtcNow;
                await _customerService.UpdateCustomerAsync(customer);
            }

            return true;
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"Exception during sync SyncCustomerAsync :{JsonConvert.SerializeObject(userProfile)}", ex);
            return false;
        }
    }


    public virtual async Task SetTokensAsync(DoJoin.Core.Domain.Customers.Customer customer, ApplicationTokenAM applicationTokenModel)
    {
        if (applicationTokenModel == null)
            return;

        //update customer attrs
        await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.AccessToken), applicationTokenModel.AccessToken);
        await _genericAttributeService.SaveAttributeAsync<DateTimeOffset>(customer, nameof(ApplicationTokenAM.AccessTokenExpireTime), applicationTokenModel.AccessTokenExpireTime);
        await _genericAttributeService.SaveAttributeAsync<int>(customer, nameof(ApplicationTokenAM.AccessTokenExpireInMinute), applicationTokenModel.AccessTokenExpireInMinute);
        await _genericAttributeService.SaveAttributeAsync<string>(customer, nameof(ApplicationTokenAM.RefreshToken), applicationTokenModel.RefreshToken);
        await _genericAttributeService.SaveAttributeAsync<DateTimeOffset>(customer, nameof(ApplicationTokenAM.RefreshTokenExpireTime), applicationTokenModel.RefreshTokenExpireTime);
        await _genericAttributeService.SaveAttributeAsync<int>(customer, nameof(ApplicationTokenAM.RefreshTokenExpireInMonth), applicationTokenModel.RefreshTokenExpireInMonth);
        await _genericAttributeService.SaveAttributeAsync<DateTimeOffset>(customer, nameof(ApplicationTokenAM.TermDate), applicationTokenModel.TermDate);
        await _genericAttributeService.SaveAttributeAsync<bool>(customer, nameof(ApplicationTokenAM.IsNewUser), applicationTokenModel.IsNewUser);
        await _genericAttributeService.SaveAttributeAsync<string[]>(customer, nameof(ApplicationTokenAM.Claims), applicationTokenModel.Claims);

    }
    public virtual async Task LogOutCustomerAsync(DoJoin.Core.Domain.Customers.Customer customer)
    {
        if (_workContext.OriginalCustomerIfImpersonated != null)
        {
            //activity log
            await _customerActivityService.InsertActivityAsync(_workContext.OriginalCustomerIfImpersonated, "Impersonation.Finished",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.Impersonation.Finished.StoreOwner"),
                    customer.Email, customer.Id),
                customer);

            await _customerActivityService.InsertActivityAsync("Impersonation.Finished",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.Impersonation.Finished.Customer"),
                    _workContext.OriginalCustomerIfImpersonated.Email, _workContext.OriginalCustomerIfImpersonated.Id),
                _workContext.OriginalCustomerIfImpersonated);

            //logout impersonated customer
            await _genericAttributeService
                .SaveAttributeAsync<int?>(_workContext.OriginalCustomerIfImpersonated, DoJoinCustomerDefaults.ImpersonatedCustomerIdAttribute, null);

            return;

        }
        //activity log
        await _customerActivityService.InsertActivityAsync(customer, "PublicStore.Logout",
        await _localizationService.GetResourceAsync("ActivityLog.PublicStore.Logout"), customer);

        //standard logout 
        await _authenticationService.SignOutAsync();

        //raise logged out event       
        await _eventPublisher.PublishAsync(new CustomerLoggedOutEvent(customer));

    }

    #region Urls
    public virtual async Task<string> GenerateUrlNameAsync(string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return str;

        //validation
        str = await _urlRecordService.GetSeNameAsync(str, _seoSettings.ConvertNonWesternChars, _seoSettings.AllowUnicodeCharsInUrls);

        //max length
        str = CommonHelper.EnsureMaximumLength(str, DoJoinSeoDefaults.SearchEngineNameLength);

        return str;
    }
    /// <summary>
    /// Generates an absolute URL for the specified store, routeName and route values
    /// </summary>
    /// <param name="storeId">Store identifier; Pass 0 to load URL of the current store</param>
    /// <param name="routeName">The name of the route that is used to generate URL</param>
    /// <param name="routeValues">An object that contains route values</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the generated URL
    /// </returns>
    public virtual async Task<string> RouteUrlAsync(int storeId = 0, string routeName = null, object routeValues = null)
    {
        try
        {
            //try to get a store by the passed identifier
            var store = await _storeService.GetStoreByIdAsync(storeId) ?? await _storeContext.GetCurrentStoreAsync()
                ?? throw new Exception("No store could be loaded");

            //ensure that the store URL is specified
            if (string.IsNullOrEmpty(store.Url))
                throw new Exception("Store URL cannot be empty");

            if (routeName == null)
                return new Uri(store.Url).AbsoluteUri;

            //generate the relative URL
            var urlHelper = _urlHelperFactory.GetUrlHelper(_actionContextAccessor.ActionContext);
            var url = urlHelper.RouteUrl(routeName, routeValues);

            //compose the result
            return new Uri(new Uri(store.Url), url).AbsoluteUri;
        }
        catch (Exception exception)
        {
            var warning = $"An error occurred while creating a link for '{routeName}', ensure that URL of the store #{storeId} is correct.";
            await _logger.WarningAsync(warning, exception);

            return string.Empty;
        }
    }


    public virtual async Task<SeoDetailAM> GetActivitySeoSectionAsync(int activityId = 0, Dictionary<string, string> routeValues = null)
    {
        var model = new SeoDetailAM();

        if (activityId > 0)
        {
            var response = await RestSharpAsync<SeoDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/SeoDetails?Id={activityId}&type={(int)SeoDetailsType.Activity}", HttpMethod.Get, IsCached: true);
           
            if (!response.Success)
                return model;

            //prevent to set dublicated english content
            if ((await _workContext.GetWorkingLanguageAsync()).Id!=1)
            {
                var engResponse = await RestSharpAsync<SeoDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/SeoDetails?Id={activityId}&type={(int)SeoDetailsType.Activity}", HttpMethod.Get, IsCached: true, languageId: 1);
                var item = await RestSharpAsync<ActivityAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activityId}", HttpMethod.Get, IsCached: true);
                
                if (engResponse.Success && item.Success)
                {
                    if ((engResponse.Result.Title == response.Result.Title) || string.IsNullOrWhiteSpace(response.Result.Title))
                        response.Result.Title = item.Result.Name.Count()>65?$"{item.Result.Name.Substring(0,65)}..." : item.Result.Name;

                    if ((engResponse.Result.Description == response.Result.Description) || string.IsNullOrWhiteSpace(response.Result.Description))
                        response.Result.Description = item.Result.Description.Count() > 150 ? $"{item.Result.Description.Substring(0,150)}..." : item.Result.Description;
                }
            }

            if (routeValues == null)
                routeValues = new Dictionary<string, string>();


            routeValues.Add("activityId", activityId.ToString());
            routeValues.Add("name", await GenerateUrlNameAsync(response.Result.Slug));
            model = response.Result;

            model.Url = await RouteUrlAsync(routeName: "ActivitiesDetails", routeValues: routeValues);
        }
        return model;
    }
    public virtual async Task<SeoDetailAM> GetCategorySeoSectionAsync(int categoryId = 0, Dictionary<string, string> routeValues = null)
    {
        var model = new SeoDetailAM();

        if (categoryId > 0)
        {

            var response = await RestSharpAsync<SeoDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/SeoDetails?Id={categoryId}&type={(int)SeoDetailsType.Category}", HttpMethod.Get, IsCached: true);
            if (!response.Success)
                return model;

            if (response.Status == (int)HttpStatusCode.NotFound)
                return model;

            if (routeValues == null)
                routeValues = new Dictionary<string, string>();

            routeValues.Add("categoryId", categoryId.ToString());
            routeValues.Add("name", await GenerateUrlNameAsync(response.Result.Slug));
            model = response.Result;

            model.Url = await RouteUrlAsync(routeName: "Category", routeValues: routeValues);

        }
        return model;
    }

    public virtual async Task<SeoDetailAM> GetComboSeoSectionAsync(int comboId = 0, Dictionary<string, string> routeValues = null)
    {
        var model = new SeoDetailAM();

        if (comboId > 0)
        {
            var response = await RestSharpAsync<SeoDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/SeoDetails?Id={comboId}&type={(int)SeoDetailsType.Combo}", HttpMethod.Get, IsCached: true);
            if (!response.Success)
                return model;

            if (routeValues == null)
                routeValues = new Dictionary<string, string>();

            routeValues.Add("comboId", comboId.ToString());
            routeValues.Add("name", await GenerateUrlNameAsync(response.Result.Slug));
            model = response.Result;

            model.Url = await RouteUrlAsync(routeName: "ComboDetails", routeValues: routeValues);

        }
        return model;
    }

    public virtual async Task<SeoDetailAM> GetCollectionSeoSectionAsync(int collectionId = 0, Dictionary<string, string> routeValues = null)
    {
        var model = new SeoDetailAM();

        if (collectionId > 0)
        {

            var response = await RestSharpAsync<SeoDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/SeoDetails?Id={collectionId}&type={(int)SeoDetailsType.Collection}", HttpMethod.Get, IsCached: true);
            if (!response.Success)
                return model;

            if (routeValues == null)
                routeValues = new Dictionary<string, string>();


            routeValues.Add("collectionId", collectionId.ToString());
            routeValues.Add("name", await GenerateUrlNameAsync(response.Result.Slug));
            model = response.Result;
            model.Url = await RouteUrlAsync(routeName: "Collection", routeValues: routeValues);
        }

        return model;
    }

    public virtual async Task<string> GetExploreUrlAsync(Dictionary<string, string> routeValues = null)
    {
        return await RouteUrlAsync(routeName: "Explore", routeValues: routeValues);
    }
    public virtual async Task<string> GetHomePageUrlAsync(Dictionary<string, string> routeValues = null)
    {
        return await RouteUrlAsync(routeName: "HomePage", routeValues: routeValues);
    }
    public virtual async Task<(string,string)> GetLatestSrcRefAsync()
    {
        var currentCustomer = await _workContext.GetCurrentCustomerAsync();

        var source = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.LogSrc);
        var reference = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.LogRef);

        return (source,reference);
    }
    public virtual async Task SetCurrentSrcRefAsync(string _src, string _ref)
    {
        var currentCustomer = await _workContext.GetCurrentCustomerAsync();

        var srcStr = await _urlRecordService.GetSeNameAsync(_src, _seoSettings.ConvertNonWesternChars, _seoSettings.AllowUnicodeCharsInUrls);
        var refStr = await _urlRecordService.GetSeNameAsync(_ref, _seoSettings.ConvertNonWesternChars, _seoSettings.AllowUnicodeCharsInUrls);

        await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.LogSrc, srcStr);
        await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.LogRef, refStr);

    }
    public virtual async Task<bool> IsLogedInAsync()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        return( await _customerService.IsRegisteredAsync(customer));
    }

    #endregion

}
