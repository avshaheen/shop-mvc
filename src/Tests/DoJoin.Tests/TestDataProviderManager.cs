using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Data;
using DoJoin.Data.Configuration;
using DoJoin.Data.DataProviders;

namespace DoJoin.Tests;

/// <summary>
/// Represents the data provider manager
/// </summary>
public partial class TestDataProviderManager : IDataProviderManager
{
    #region Properties

    /// <summary>
    /// Gets data provider
    /// </summary>
    public IDoJoinDataProvider DataProvider
    {
        get
        {
            return Singleton<DataConfig>.Instance.DataProvider switch
            {
                DataProviderType.SqlServer => new MsSqlDoJoinDataProvider(),
                DataProviderType.MySql => new MySqlDoJoinDataProvider(),
                DataProviderType.PostgreSQL => new PostgreSqlDataProvider(),
                DataProviderType.Unknown => new SqLiteDoJoinDataProvider(),
                _ => throw new DoJoinException($"Unknown [{Singleton<DataConfig>.Instance.DataProvider}] DataProvider")
            };
        }
    }

    #endregion
}