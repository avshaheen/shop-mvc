using FluentValidation;
using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Orders;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Orders;

public partial class ReturnRequestReasonValidator : BaseDoJoinValidator<ReturnRequestReasonModel>
{
    public ReturnRequestReasonValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Settings.Order.ReturnRequestReasons.Name.Required"));

        SetDatabaseValidationRules<ReturnRequestReason>();
    }
}