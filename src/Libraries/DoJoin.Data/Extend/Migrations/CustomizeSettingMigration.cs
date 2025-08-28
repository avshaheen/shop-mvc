using DoJoin.Core.Domain.Configuration;
using DoJoin.Data;
using DoJoin.Data.Migrations;
using FluentMigrator;
namespace Fpc.Data.Extened.Migrations.FromFPC
{
    [DoJoinMigration("2025-06-27 20:57:00", "customize setting", UpdateMigrationType.Data)]
    public class CustomizeSettingMigration : Migration
    {
        protected readonly IDoJoinDataProvider _dataProvider;

        public CustomizeSettingMigration(IDoJoinDataProvider dataProvider)
        {
            _dataProvider = dataProvider;
        }

        public override void Up()
        {

            var setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "customersettings.hidedownloadableproductstab");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "True";

                _dataProvider.UpdateEntity(targetSetting);
            }

             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "ordersettings.returnrequestsenabled");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }
            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "customersettings.hidedownloadableproductstab");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "True";

                _dataProvider.UpdateEntity(targetSetting);
            }            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "customersettings.hidebackinstocksubscriptionstab");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "True";

                _dataProvider.UpdateEntity(targetSetting);
            }
                
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "rewardpointssettings.enabled");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }
                
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.showproductreviewstabonaccountpage");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }
                            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.showsharebutton");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }                            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.emailafriendenabled");

            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }                 
            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.compareproductsenabled");
            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }     
            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.searchpageallowcustomerstoselectpagesize");
            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }
            
             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.searchpageproductsperpage");
            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "10";

                _dataProvider.UpdateEntity(targetSetting);
            }            

             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "catalogsettings.searchpagepricerangefiltering");
            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }

             setting = _dataProvider.GetTable<Setting>().Where(s => s.Name == "ordersettings.termsofserviceonshoppingcartpage");
            if (setting.Any())
            {
                var targetSetting = setting.FirstOrDefault();
                targetSetting.Value = "False";

                _dataProvider.UpdateEntity(targetSetting);
            }


        }
        public override void Down()
        {
            //add the downgrade logic if necessary 
        }
    }
}
