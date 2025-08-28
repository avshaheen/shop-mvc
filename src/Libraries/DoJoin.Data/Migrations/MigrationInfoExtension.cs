using System.Reflection;
using FluentMigrator.Infrastructure;

namespace DoJoin.Data.Migrations;

public static partial class MigrationInfoExtension
{
    /// <summary>
    /// Gets the flag which indicate whether the migration should be applied into DB on the debug mode
    /// </summary>
    public static bool IsNeedToApplyInDbOnDebugMode(this IMigrationInfo info)
    {
        var applyInDbOnDebugMode = info.Migration.GetType().GetCustomAttribute<DoJoinMigrationAttribute>()?.ApplyInDbOnDebugMode;

        return applyInDbOnDebugMode ?? true;
    }
}
