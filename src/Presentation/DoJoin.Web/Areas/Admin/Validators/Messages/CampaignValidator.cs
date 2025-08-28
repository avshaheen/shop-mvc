using FluentValidation;
using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Localization;
using DoJoin.Web.Areas.Admin.Models.Messages;
using DoJoin.Web.Framework.Validators;

namespace DoJoin.Web.Areas.Admin.Validators.Messages;

public partial class CampaignValidator : BaseDoJoinValidator<CampaignModel>
{
    public CampaignValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Promotions.Campaigns.Fields.Name.Required"));

        RuleFor(x => x.Subject).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Promotions.Campaigns.Fields.Subject.Required"));

        RuleFor(x => x.Body).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Promotions.Campaigns.Fields.Body.Required"));

        SetDatabaseValidationRules<Campaign>();
    }
}