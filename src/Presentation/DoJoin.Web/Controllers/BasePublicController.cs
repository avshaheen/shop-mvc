using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Common;
using DoJoin.Services.Extend.Models;
using DoJoin.Web.Framework.Controllers;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Net;



namespace DoJoin.Web.Controllers;

[CheckIpBacklist]
[WwwRequirement]
[CheckLanguageSeoCode]
[CheckAccessPublicStore]
[CheckAccessClosedStore]
[CheckDiscountCoupon]
[CheckAffiliate]
[OnliveWithApi]
public abstract partial class BasePublicController : BaseController
{
    protected virtual IActionResult InvokeHttp404()
    {
        Response.StatusCode = 404;
        return new EmptyResult();
    }
    protected virtual BaseResponseModel<T> InvokeHttp404Json<T>()
    {
        Response.StatusCode = 404;
        return new BaseResponseModel<T>()
        {

            RedirectUrl = Url.RouteUrl("PageNotFound"),
            Status = (int)HttpStatusCode.NotFound,
            Message = "NotFound"
        };
    }
    protected virtual BaseResponseModel<T> InvokeUserLoggedIn<T>()
    {
        return new BaseResponseModel<T>()
        {

            RedirectUrl = Url.RouteUrl("HomePage"),
            Status = 200,
            Message = "User has been logged in"
        };
    }

}