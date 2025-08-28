using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Catalog;
using DoJoin.Services.Directory;

namespace DoJoin.Services.Extend.Api
{
    public static class Extensions
    {
   
        public static string CommonNumberFormat(this int number)
        {
            if (number == 0) return "0";

            return number.ToString("##,#");
        }
        public static string GetTimeWithTimeZone(this DateTimeOffset dateTime, string TimeZone, string format)
        {
            try
            {
                var result = GetTimeWithTimeZoneValue(dateTime,  TimeZone);
                 return result.ToString(format); 
            }
            catch
            {
                return "";
            }
        }

        public static DateTimeOffset GetTimeWithTimeZoneValue(this DateTimeOffset dateTime, string TimeZone)
        {
            try
            {
                var timeZones = TimeZoneInfo.GetSystemTimeZones();
                var targetZone = timeZones.Where(t => t.BaseUtcOffset == TimeSpan.Parse(TimeZone.Replace("+", ""))).FirstOrDefault();
                var thisDate = TimeZoneInfo.ConvertTimeFromUtc(dateTime.DateTime, targetZone);
                return new DateTimeOffset(thisDate, targetZone.BaseUtcOffset);
            }
            catch
            {
                return dateTime;
            }
        }
        public static bool IsExpired(this DateTime dateTime,DateTime currentDate)
        {
            return dateTime < DateTime.Now;
        }

        public static async Task<string> RenderPriceAsync(this double price)
        {
            var _currencyService = EngineContext.Current.Resolve<ICurrencyService>();
            var _priceFormatter = EngineContext.Current.Resolve<IPriceFormatter>();
            var _workContext = EngineContext.Current.Resolve<IWorkContext>();

            var convertedValue = await _currencyService.ConvertFromPrimaryExchangeRateCurrencyAsync((decimal)price, await _workContext.GetWorkingCurrencyAsync());
            return await _priceFormatter.FormatPriceAsync(convertedValue);
        }

        public static async Task<double> RenderPriceValueAsync(this double price)
        {
            var _currencyService = EngineContext.Current.Resolve<ICurrencyService>();
            var _workContext = EngineContext.Current.Resolve<IWorkContext>();

            var convertedValue = await _currencyService.ConvertFromPrimaryExchangeRateCurrencyAsync((decimal)price, await _workContext.GetWorkingCurrencyAsync());
            return (double)convertedValue;
        }
    }
}
