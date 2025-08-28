namespace DoJoin.Data.Mapping;

public partial class DoJoinEntityDescriptor
{
    public DoJoinEntityDescriptor()
    {
        Fields = new List<DoJoinEntityFieldDescriptor>();
    }

    public string EntityName { get; set; }
    public string SchemaName { get; set; }
    public ICollection<DoJoinEntityFieldDescriptor> Fields { get; set; }
}