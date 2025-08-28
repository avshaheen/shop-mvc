using DoJoin.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace DoJoin.Web.Extend.Controllers
{
    public class B2bController : BaseApiController
    {
        [HttpPost]
        public IActionResult Login()
        {
            return Json("");
        }

        [HttpPost]
        public IActionResult Register()
        {
            return Json("");
        }

        [HttpPost]
        public IActionResult CompleteProfile()
        {
            return Json("");
        }


        [HttpPost]
        public IActionResult ChangeEmail()
        {
            return Json("");
        }

        [HttpPost]
        public IActionResult Documents()
        {
            return Json("");
        }



    }
}
