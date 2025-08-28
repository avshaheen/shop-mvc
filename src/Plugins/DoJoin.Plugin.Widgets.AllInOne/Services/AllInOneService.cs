using DoJoin.Core;
using DoJoin.Data;
using DoJoin.Plugin.Widgets.AllInOne.Domain;
using DoJoin.Plugin.Widgets.AllInOne.Infrastructure.Cache;

namespace DoJoin.Plugin.Widgets.AllInOne.Services
{
    /// <summary>
    /// AllInOne service
    /// </summary>
    public partial class AllInOneService : IAllInOneService
    {
        #region Fields


        private readonly IRepository<AllInOneObject> _allInOneRepository;


        #endregion

        #region Ctor

        public AllInOneService(
            IRepository<AllInOneObject> allInOneRepository

            )
        {
            _allInOneRepository = allInOneRepository;
        }

        #endregion

        #region Methods
        public virtual async Task DeleteAllInOneAsync(AllInOneObject allInOne)
        {
            await _allInOneRepository.DeleteAsync(allInOne);
        }

        public virtual async Task<AllInOneObject> GetAllInOneByIdAsync(int allInOneId)
        {
            var allInOneObject = await _allInOneRepository.GetByIdAsync(allInOneId);
            return allInOneObject;
        }
        public virtual async Task<IPagedList<AllInOneObject>> GetAllInOnesAsync(string name = "", int pageIndex = 0, int pageSize = 2147483647)
        {
            var result = await _allInOneRepository.GetAllPagedAsync(query =>
           {
               if (!string.IsNullOrWhiteSpace(name))
                   query = query.Where(s => s.Name.Contains(name));

               query = query.OrderBy(i => i.DisplayOrder);
               return query;
           });
            return result;
        }
        public virtual async Task<IList<AllInOneObject>> GetAllInOnesByWidgetZonesAsync(string widgetZones)
        {
            var result = await _allInOneRepository.GetAllAsync(query =>
            {
                query = query.Where(s => (s.SystemWidgetZone.Equals(widgetZones) || s.CustomWidgetZone.Equals(widgetZones)) && s.Published);
                query = query.OrderBy(i => i.DisplayOrder);
                return query;
            }, cache => cache.PrepareKeyForDefaultCache(CacheDefaults.ALLINONESBYWidgetZones, widgetZones));

            return result;
        }

        public virtual async Task<IList<string>> GetAllInOnesWidgetZonesAsync()
        {
            var allWidgetZones = await _allInOneRepository.Table
                .Where(x => x.Published).Where(i=> (i.CustomWidgetZone == null || i.CustomWidgetZone.Trim() == string.Empty))
               .Select(x => x.SystemWidgetZone)
               .Distinct()
               .ToListAsync();

            allWidgetZones.AddRange(await _allInOneRepository.Table
                .Where(x => x.Published)
               .Select(x => x.CustomWidgetZone)
               .Distinct()
               .ToListAsync());

            return allWidgetZones;

        }


        public virtual async Task InsertAllInOneAsync(AllInOneObject allInOne)
        {
            await _allInOneRepository.InsertAsync(allInOne);
        }

        public virtual async Task UpdateAllInOneAsync(AllInOneObject allInOne)
        {
            await _allInOneRepository.UpdateAsync(allInOne);
        }
        #endregion




    }
}
