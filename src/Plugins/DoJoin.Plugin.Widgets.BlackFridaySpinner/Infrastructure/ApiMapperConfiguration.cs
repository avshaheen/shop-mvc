using AutoMapper;
using DoJoin.Core.Infrastructure.Mapper;
using DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;


namespace DoJoin.Plugin.Widgets.BlackFridaySpinner.Infrastructure;

/// <summary>
/// AutoMapper configuration for admin area models
/// </summary>
public partial class ApiMapperConfiguration : Profile, IOrderedMapperProfile
{
    #region Ctor

    public ApiMapperConfiguration()
    {
   
        CreateMap<CampignPrizeAM, CampignPrizeModel>();
        CreateMap<CampaignOrderItemCreatedAM, CampignPrizeItemsModel>();
    }

    #endregion


    #region Properties

    /// <summary>
    /// Order of this mapper implementation
    /// </summary>
    public int Order => 0;

    #endregion
}