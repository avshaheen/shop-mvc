namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record OrderOptionAM :BaseApiEntity
    {
        public string Name { get; set; }

        public double Price { get; set; }

        public int Quantity { get; set; }

    }
}