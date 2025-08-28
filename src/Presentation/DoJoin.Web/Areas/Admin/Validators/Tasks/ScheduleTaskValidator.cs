using FluentValidation;
using DoJoin.Core.Domain.ScheduleTasks;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Tasks;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Tasks;

public partial class ScheduleTaskValidator : BaseDoJoinValidator<ScheduleTaskModel>
{
    public ScheduleTaskValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.System.ScheduleTasks.Name.Required"));
        RuleFor(x => x.Seconds).GreaterThan(0).WithMessageAwait(localizationService.GetResourceAsync("Admin.System.ScheduleTasks.Seconds.Positive"));

        SetDatabaseValidationRules<ScheduleTask>();
    }
}