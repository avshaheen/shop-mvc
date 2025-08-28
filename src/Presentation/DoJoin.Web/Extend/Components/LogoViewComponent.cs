//using Microsoft.AspNetCore.Mvc;
//using DoJoin.Web.Factories;
//using DoJoin.Web.Framework.Components;

//namespace DoJoin.Web.Components;

//public partial class LogoViewComponent : DoJoinViewComponent
//{
//    protected readonly ICommonModelFactory _commonModelFactory;

//    public LogoViewComponent(ICommonModelFactory commonModelFactory)
//    {
//       // _commonModelFactory = commonModelFactory;
//    }

//    public async Task<IViewComponentResult> InvokeAsync()
//    {
//        //var model = await _commonModelFactory.PrepareLogoModelAsync();
//        return View();
//    }
//}