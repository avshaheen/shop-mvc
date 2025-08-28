using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Services.Extend.Models
{
    public record BaseResponseModel<T>()
    {
        public T Result { get; set; }
        public int Status { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string RedirectUrl { get; set; }
    }

}
