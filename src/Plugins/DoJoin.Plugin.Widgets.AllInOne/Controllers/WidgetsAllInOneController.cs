using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Plugin.Widgets.AllInOne.Domain;
using DoJoin.Plugin.Widgets.AllInOne.Models;
using DoJoin.Plugin.Widgets.AllInOne.Services;
using DoJoin.Services;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Services.Security;
using DoJoin.Web.Areas.Admin.Factories;
using DoJoin.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Controllers;
using DoJoin.Web.Framework.Factories;
using DoJoin.Web.Framework.Models.Extensions;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace DoJoin.Plugin.Widgets.AllInOne.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.ADMIN)]
    [AutoValidateAntiforgeryToken]
    public class WidgetsAllInOneController : BasePluginController
    {
        private readonly IAllInOneService _allInOneService;
        private readonly ILocalizationService _localizationService;
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly ILocalizedEntityService _localizedEntityService;

        public WidgetsAllInOneController(
                IAllInOneService allInOneService,
                ILocalizationService localizationService,
                IPermissionService permissionService,
                INotificationService notificationService,
                IBaseAdminModelFactory baseAdminModelFactory,
                ILocalizedModelFactory localizedModelFactory,
                ILocalizedEntityService localizedEntityService
                )
        {
            _allInOneService = allInOneService;
            _localizationService = localizationService;
            _permissionService = permissionService;
            _notificationService = notificationService;
            _baseAdminModelFactory = baseAdminModelFactory;
            _localizedModelFactory = localizedModelFactory;
            _localizedEntityService = localizedEntityService;
        }
        protected virtual async Task<AllInOneModel> PrepareAllInOneModelAsync(AllInOneModel model, AllInOneObject allInOne, bool excludeProperties = false)
        {
            //SystemWidgetZones
            if (allInOne == null)
                model.Published = true;

            var allWidgetZones = await _baseAdminModelFactory.GetWidgetZoneSelectListItems();

            //insert this default item at first
            model.AvailableSystemWidgetZones.Add(new SelectListItem { Text = "_", Value = "_" });

            //add system widgetzones
            foreach (var widgetZone in allWidgetZones)
                model.AvailableSystemWidgetZones.Add(widgetZone);



            Func<AllInOnLocalizedModel, int, Task> localizedModelConfiguration = null;

            //WidgetTypes
            var WidgetTypes = await WidgetTypeEnum.SimpleHtmlText.ToSelectListAsync();
            foreach (var WidgetType in WidgetTypes)
                model.AvailableWidgetTypes.Add(WidgetType);



            //prepare available categories
            await _baseAdminModelFactory.PrepareCategoriesAsync(model.AvailableCategories, true, "-");

            //prepare available manufacturers
            await _baseAdminModelFactory.PrepareManufacturersAsync(model.AvailableManufacturers, true, "-");

            //prepare available stores
            await _baseAdminModelFactory.PrepareVendorsAsync(model.AvailableVendors, true, "-");

            if (allInOne != null)
            {
                //define localized model configuration action
                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(allInOne, entity => entity.Name, languageId, false, false);
                    locale.HtmlCode = await _localizationService.GetLocalizedAsync(allInOne, entity => entity.HtmlCode, languageId, false, false);
                };
            }

            //prepare localized models
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);

            return model;

        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(AllInOneObject allInOneObject, AllInOneModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(allInOneObject,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(allInOneObject,
                    x => x.HtmlCode,
                    localized.HtmlCode,
                    localized.LanguageId);
            }
        }
        [AuthorizeAdmin]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var searchModel = new WidgetsAllInOneSearchModel();
            searchModel.SetGridPageSize();
            searchModel.UnderWidgetPage = true;

            return View($"~/Plugins/{PluginSettings.PluginDirectoryName}/Views/WidgetsAllInOne/Grid.cshtml", searchModel);

        }

        public async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var model = await PrepareAllInOneModelAsync(new AllInOneModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public async Task<IActionResult> Create(AllInOneModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {

                var allInOne = model.ToEntity<AllInOneObject>();

                await _allInOneService.InsertAllInOneAsync(allInOne);

                //locales
                await UpdateLocalesAsync(allInOne, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Widgets.AllInOne.Added"), true);
                return continueEditing ? RedirectToAction("Edit", new { id = allInOne.Id }) : RedirectToAction("List");
            }

            return View(await PrepareAllInOneModelAsync(model, null));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var allInOneById = await _allInOneService.GetAllInOneByIdAsync(id);
            if (allInOneById != null)
            {
                await _allInOneService.DeleteAllInOneAsync(allInOneById);
                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Widgets.AllInOne.Deleted"), true);
            }
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            var allInOneById = await _allInOneService.GetAllInOneByIdAsync(id);
            if (allInOneById == null)
            {
                return RedirectToAction("List");
            }
            var model = allInOneById.ToModel<AllInOneModel>();
            return View(await PrepareAllInOneModelAsync(model, allInOneById));
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public async Task<IActionResult> Edit(AllInOneModel model, bool continueEditing)
        {
            var allInOneById = await _allInOneService.GetAllInOneByIdAsync(model.Id);
            if (allInOneById == null)
            {
                return RedirectToAction("List");
            }
            if (ModelState.IsValid)
            {
                var entity = model.ToEntity<AllInOneObject>();

                await _allInOneService.UpdateAllInOneAsync(entity);

                //locales
                await UpdateLocalesAsync(entity, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Widgets.AllInOne.Updated"), true);
                return continueEditing ? RedirectToAction("Edit", allInOneById.Id) : RedirectToAction("List");
            }
            return View(await PrepareAllInOneModelAsync(model, allInOneById, true));
        }

        public IActionResult Index()
        {
            return RedirectToAction("List");
        }


        public IActionResult List()
        {
            var searchModel = new WidgetsAllInOneSearchModel();
            searchModel.SetGridPageSize();
            return View(searchModel);
        }

        [HttpPost]
        public async Task<IActionResult> List(WidgetsAllInOneSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var AllInOnelist = await _allInOneService.GetAllInOnesAsync("", searchModel.Page - 1, searchModel.PageSize);

            //prepare list model
            var model = await new WidgetsAllInOneListModel().PrepareToGridAsync(searchModel, AllInOnelist, () =>
             {
                 return AllInOnelist.SelectAwait(async AllInOne =>
              {
                  //fill in model values from the entity
                  var allInOneModel = AllInOne.ToModel<AllInOneModel>();
                  allInOneModel.SystemWidgetZone = await _localizationService.GetResourceAsync(AllInOne.SystemWidgetZone);
                  return allInOneModel;
              });
             });

            return Json(model);
        }


    }
}