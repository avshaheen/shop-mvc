namespace DoJoin.Services.Extend.Models.Core.Reviews
{
    public partial record ReviewAM : BaseApiEntity
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Avatar { get; set; }

        public DateTimeOffset CreationTime { get; set; }

        public int Rate { get; set; }

        public string Text { get; set; }
    }
}
