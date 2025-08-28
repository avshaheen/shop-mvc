using DoJoin.Core.Domain.Localization;
using DoJoin.Core.Domain.Orders;
using DoJoin.Services.ExportImport.Help;

namespace DoJoin.Services.ExportImport;

public partial class ImportOrderMetadata
{
    public int EndRow { get; internal set; }

    public PropertyManager<Order, Language> Manager { get; internal set; }

    public IList<PropertyByName<Order, Language>> Properties { get; set; }

    public int CountOrdersInFile { get; set; }

    public PropertyManager<OrderItem, Language> OrderItemManager { get; internal set; }

    public List<Guid> AllOrderGuids { get; set; }

    public List<Guid> AllCustomerGuids { get; set; }
}