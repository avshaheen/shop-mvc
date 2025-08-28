using DoJoin.Core;
using DoJoin.Plugin.Widgets.AllInOne.Domain;

namespace DoJoin.Plugin.Widgets.AllInOne.Services
{
    /// <summary>
    /// AllInOne service
    /// </summary>
    public interface IAllInOneService
    {
        #region Methods
         Task DeleteAllInOneAsync(AllInOneObject allInOne);
         Task<AllInOneObject> GetAllInOneByIdAsync(int allInOneId);
         Task<IPagedList<AllInOneObject>> GetAllInOnesAsync(string name = "", int pageIndex = 0, int pageSize = 2147483647);
         Task<IList<AllInOneObject>> GetAllInOnesByWidgetZonesAsync(string widgetZones);
         Task<IList<string>> GetAllInOnesWidgetZonesAsync();
         Task InsertAllInOneAsync(AllInOneObject allInOne);
         Task UpdateAllInOneAsync(AllInOneObject allInOne);

        #endregion
    }
}
