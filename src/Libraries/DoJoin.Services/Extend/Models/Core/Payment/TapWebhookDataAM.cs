namespace DoJoin.Services.Extend.Models.Core.Payment
{
    public partial record TapWebhookDataAM : BaseApiEntity
    {
        public TapWebhookDataAM()
        {
            Metadata = new Metadata();
            Order = new Order();
            Transaction = new Transaction();
            Reference = new Reference();
            Card = new Card();
            Customer = new Customer();
        }
        public string Status { get; set; }

        public double Amount { get; set; }

        public string Currency { get; set; }

        public bool SaveCard { get; set; }

        public Metadata Metadata { get; set; }

        public Order Order { get; set; }

        public Transaction Transaction { get; set; }

        public Reference Reference { get; set; }

        public Card Card { get; set; }

        public Customer Customer { get; set; }
    }

    public partial record Card
    {
        public string Id { get; set; }

        public string Object { get; set; }

        public string FirstSix { get; set; }

        public string FirstEight { get; set; }

        public string Scheme { get; set; }

        public string Brand { get; set; }

        public string LastFour { get; set; }
    }

    public partial record Customer
    {
        public string Id { get; set; }

        public string Email { get; set; }
    }

    public partial record Metadata
    {
        public string Udf1 { get; set; }

        public string Udf2 { get; set; }
    }

    public partial record Order
    {
        public string Id { get; set; }
    }

    public partial record Reference
    {
        public string Payment { get; set; }

        public string Gateway { get; set; }
    }

    public partial record Transaction
    {
        public string Created { get; set; }
    }
}
