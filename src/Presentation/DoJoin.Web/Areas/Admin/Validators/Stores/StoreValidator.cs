using FluentValidation;
using DoJoin.Core.Domain.Stores;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Stores;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Stores;

public partial class StoreValidator : BaseDoJoinValidator<StoreModel>
{
    public StoreValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Stores.Fields.Name.Required"));
        RuleFor(x => x.Url).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Stores.Fields.Url.Required"));

        SetDatabaseValidationRules<Store>();
    }
}