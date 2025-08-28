using DoJoin.Core;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Localization;
using DoJoin.Core.Domain.Logging;
using DoJoin.Core.Domain.ScheduleTasks;
using DoJoin.Data.Mapping;
using DoJoin.Data.Migrations;
using FluentMigrator;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;


namespace DoJoin.Data.Extend.Migrations.ShrinkCustomerTable;

[DoJoinUpdateMigration("2024-04-20 00:00:00", "ShrinkCustomerTable", UpdateMigrationType.Data)]
public class DataMigration : Migration
{
    protected readonly IDoJoinDataProvider _dataProvider;

    public DataMigration(IDoJoinDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {

        var activeCustomer = _dataProvider.GetTable<Customer>().Where(c=>c.Email != null).ToList();
        var allCustomer = _dataProvider.GetTable<Customer>().ToList();
        foreach (var customer in allCustomer)
        {
            _dataProvider.DeleteEntity(customer);
        }
        _dataProvider.ExecuteNonQueryAsync($@"delete from ""Customer_CustomerRole_Mapping""");
        _dataProvider.ExecuteNonQueryAsync($@"delete from ""CustomerAddresses""");
        _dataProvider.ExecuteNonQueryAsync($@"delete from ""Log""");
        _dataProvider.ExecuteNonQueryAsync($@"delete from ""GenericAttribute""");
        _dataProvider.ExecuteNonQueryAsync($@"delete from ""ActivityLog""");

        _dataProvider.ExecuteNonQueryAsync($@"ALTER SEQUENCE ""Customer_Id_seq"" RESTART WITH 1");

        foreach (var customer in activeCustomer)
        {
            _dataProvider.InsertEntity(customer);

            if (customer.Phone == "9374847653")
            {
                var map1 = new CustomerCustomerRoleMapping()
                {
                    CustomerId = customer.Id,
                    CustomerRoleId = 1
                };
                _dataProvider.InsertEntity(map1);
            }
            
            if (customer.Email.Contains("builtin"))
            {
                var map3 = new CustomerCustomerRoleMapping()
                {
                    CustomerId = customer.Id,
                    CustomerRoleId = 4
                };
                _dataProvider.InsertEntity(map3);

            }
            else
            {
                var map4 = new CustomerCustomerRoleMapping()
                {
                    CustomerId = customer.Id,
                    CustomerRoleId = 3
                };
                _dataProvider.InsertEntity(map4);

            }

            var customerPassword = new CustomerPassword
            {
                CustomerId = customer.Id,
                PasswordFormat = PasswordFormat.Encrypted,
                CreatedOnUtc = DateTime.UtcNow
            };

            using var provider = RandomNumberGenerator.Create();
            var buff = new byte[5];
            provider.GetBytes(buff);

            var saltKey = Convert.ToBase64String(buff);

            customerPassword.PasswordSalt = saltKey;
            customerPassword.Password = HashHelper.CreateHash(Encoding.UTF8.GetBytes(string.Concat($"!{customer.Phone}!", saltKey)), "SHA512");


            _dataProvider.InsertEntity(customerPassword);

        }

    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}