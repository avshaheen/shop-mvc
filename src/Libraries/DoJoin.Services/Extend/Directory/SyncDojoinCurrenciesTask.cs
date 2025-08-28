using DoJoin.Core.Configuration;
using DoJoin.Core.Domain.Directory;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.ScheduleTasks;

namespace DoJoin.Services.Directory;

/// <summary>
/// Represents a task for updating exchange rates
/// </summary>
public partial class SyncDojoinCurrenciesTask : IScheduleTask
{
    #region Fields

    protected readonly CurrencySettings _currencySettings;
    protected readonly ICurrencyService _currencyService;
    protected readonly AppSettings _appSettings;
    protected readonly IApiHelper _apiHelper;


    #endregion

    #region Ctor

    public SyncDojoinCurrenciesTask(CurrencySettings currencySettings,
        ICurrencyService currencyService,
        AppSettings appSettings,
         IApiHelper apiHelper)
    {
        _currencySettings = currencySettings;
        _currencyService = currencyService;
        _appSettings = appSettings;
        _apiHelper = apiHelper;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Executes a task
    /// </summary>
    public async System.Threading.Tasks.Task ExecuteAsync()
    {
        var appSettings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get);
        if (appSettings.Status == 200)
        {
            var currencies = await _currencyService.GetAllCurrenciesAsync(showHidden: true);
            foreach (var currency in currencies)
            {
                currency.Published = false;
                await _currencyService.UpdateCurrencyAsync(currency);
            }

            if (appSettings.Result.Currencies != null && appSettings.Result.Currencies.Any())
            {

                foreach (var apiCurrency in appSettings.Result.Currencies)
                {
                    var targetCurrency = currencies.Where(c => c.CurrencyCode == apiCurrency.Code);
                    if (targetCurrency.Any())
                    {
                        var entityCurrency = targetCurrency.FirstOrDefault();
                        entityCurrency.Name = apiCurrency.Name;
                        entityCurrency.Rate = (decimal)apiCurrency.ConversionRate;
                        entityCurrency.UpdatedOnUtc = DateTime.UtcNow;
                        entityCurrency.Published = true;

                        await _currencyService.UpdateCurrencyAsync(entityCurrency);

                    }
                    else
                    {
                        await _currencyService.InsertCurrencyAsync(new Currency
                        {
                            CurrencyCode = apiCurrency.Code,
                            Name = apiCurrency.Name,
                            CreatedOnUtc = DateTime.UtcNow,
                            UpdatedOnUtc = DateTime.UtcNow,
                            Published = true,
                            Rate = (decimal)apiCurrency.ConversionRate
                        });
                    }
                }

            }

        }
    }
    #endregion
}