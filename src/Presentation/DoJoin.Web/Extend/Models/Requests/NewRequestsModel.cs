namespace DoJoin.Web.Extend.Models.Requests
{
    public record NewRequestsModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Text { get; set; }
        public string link { get; set; }
        public string Describe { get; set; }

    }
}
