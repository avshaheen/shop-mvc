using DoJoin.Core.Domain.Configuration;
using DoJoin.Data.Migrations;
using FluentMigrator;

namespace DoJoin.Data.Extend.Migrations.SetDefaultStore;

[DoJoinMigration("2025-08-24 02:16:00", "SetDefaultStore Nest")]
public class ApplyCustomSetting : Migration
{
    protected readonly IDoJoinDataProvider _dataProvider;

    public ApplyCustomSetting(IDoJoinDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {

        var defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "storeinformationsettings.defaultstoretheme", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "Nest";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }

         defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "catalogsettings.showsharebutton", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }
         defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "catalogsettings.emailafriendenabled", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }        
        
        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "customersettings.hidedownloadableproductstab", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "True";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }        

        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "ordersettings.returnrequestsenabled", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }

        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "rewardpointssettings.enabled", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }
        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "customersettings.allowcustomerstouploadavatars", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }        
        
        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "forumsettings.allowcustomerstomanagesubscriptions", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }        

        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "catalogsettings.showproductreviewstabonaccountpage", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "False";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }

        defaultstoretheme = _dataProvider.GetTable<Setting>().FirstOrDefault(st => string.Compare(st.Name, "customersettings.hidebackinstocksubscriptionstab", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (defaultstoretheme is not null)
        {
            defaultstoretheme.Value = "True";
            _dataProvider.UpdateEntity(defaultstoretheme);
        }

    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}