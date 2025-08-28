using DoJoin.Core.Caching;

namespace DoJoin.Services.Api
{
    public static partial class DoJoinApiDefaults
    {
        /// <summary>
        /// Key for Api tag list model
        /// </summary>
        /// <remarks>
        /// {0} : baseUrl
        /// {1} : webServiceAddress
        /// {2} : methodType
        /// </remarks>
        public static CacheKey ApiGatewayCacheKey => new("DoJoin.ApiGateway.{0}.{1}.{2}.{3}.{4}.{5}.{6}", ApiPrefix);

        /// <summary>
        /// Gets a key pattern to clear cache
        /// </summary>
        public static string ApiPrefix => "DoJoin.HomeApi.";

    }
}
