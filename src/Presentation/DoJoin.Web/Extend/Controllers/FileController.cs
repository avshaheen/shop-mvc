using DoJoin.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace DoJoin.Web.Extend.Controllers
{
    public class FileController : BaseApiController
    {
        [HttpPost]
        public IActionResult Image()
        {
            return Json("");

        }

        [HttpPost]
        public IActionResult B2BDocument()
        {
            return Json("");

        }

        [HttpPost]
        public IActionResult B2BTopupReceipt()
        {
            return Json("");

        }

    }
}
