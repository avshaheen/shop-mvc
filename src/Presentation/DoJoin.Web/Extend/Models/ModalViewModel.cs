namespace DoJoin.Web.Extend.Models
{
    public partial record ModalViewModel : BaseResultModel
    {
        public string BodyComponentOrPartialName { get; set; }
        public string ModalId { get; set; }
        public bool IsPartial { get; set; }
        public string ReturnId { get; set; }
        public string CloseId { get; set; }
        public bool HasCloseButton { get; set; }
        public string Title { get; set; }
        public object TModel { get; set; }
        public string SizeClass { get; set; }

    }
}
