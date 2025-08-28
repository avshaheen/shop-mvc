using DocumentFormat.OpenXml.Spreadsheet;

namespace DoJoin.Web.Extend.Models
{
    public partial record BaseFrontResponseModel<T>()
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Result { get; set; }


    }
}
