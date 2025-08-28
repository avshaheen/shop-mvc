using DoJoin.Services.Extend.Models;

public partial record CartOptionAM : BaseApiEntity
{
    public string Name { get; set; }

    public int Quantity { get; set; }

    public double Price { get; set; }
}