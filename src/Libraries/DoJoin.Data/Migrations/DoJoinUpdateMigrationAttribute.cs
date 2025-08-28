using DoJoin.Core;

namespace DoJoin.Data.Migrations;

/// <summary>
/// Attribute for update migration
/// </summary>
public partial class DoJoinUpdateMigrationAttribute : DoJoinMigrationAttribute
{
    /// <summary>
    /// Initializes a new instance of the DoJoinUpdateMigrationAttribute class
    /// </summary>
    /// <param name="dateTime">The migration date time string to convert on version</param>
    /// <param name="dojoinVersion">dojoinWeb full version</param>
    /// <param name="migrationType">The migration type</param>
    public DoJoinUpdateMigrationAttribute(string dateTime, string dojoinVersion, UpdateMigrationType migrationType) :
        base(dateTime, dojoinVersion, migrationType, MigrationProcessType.Update)
    {
        ApplyInDbOnDebugMode = !_config.DoJoinVersion.Equals(DoJoinVersion.CURRENT_VERSION, StringComparison.CurrentCultureIgnoreCase);
    }
}