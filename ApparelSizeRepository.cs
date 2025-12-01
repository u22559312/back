using Microsoft.EntityFrameworkCore;
using RunningSystemAPI.Context;
using RunningSystemAPI.Models.Apparels;
using RunningSystemAPI.Models.IRepositories;
using System.Linq;
using System.Threading.Tasks;

namespace RunningSystemAPI.Models.Repositories
{
    public class ApparelSizeRepository : IApparelSizeRepository
    {
        private readonly AppDbContext _appDbContext;

        public ApparelSizeRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<ApparelSize[]> GetAllApparelSizesAsync()
        {
            IQueryable<ApparelSize> query = _appDbContext.ApparelSizes;
            return await query.ToArrayAsync();
        }

        public async Task<ApparelSize> GetApparelSizeAsync(int sizeId)
        {
            return await _appDbContext.ApparelSizes
                .FirstOrDefaultAsync(a => a.ApparelSizeId == sizeId); 
        }

        public async Task<ApparelSize_Apparel[]> GetSizesByApparelIdAsync(int apparelId)
        {
            return await _appDbContext.ApparelSize_Apparels
                .Where(ac => ac.ApparelId == apparelId)
                .ToArrayAsync();
        }

        public void Add<T>(T entity) where T : class
        {
            _appDbContext.Add(entity);
        }

        public void Remove<T>(T entity) where T : class
        {
            _appDbContext.Remove(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync() > 0;
        }
    }
}
