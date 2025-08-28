namespace DoJoin.Web.Extend.Models
{
    public partial record TamaraModel : BaseResultModel
    {
        public double Price { get; set; }
        public string TamaraPublicKey { get; set; }
        public string Language { get; set; }
    }
}
