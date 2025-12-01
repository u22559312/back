using Microsoft.EntityFrameworkCore;
using RunningSystemAPI.Context;
using RunningSystemAPI.Models.Apparels;
using RunningSystemAPI.Models.IRepositories;
using System.Linq;
using System.Threading.Tasks;

namespace RunningSystemAPI.Models.Repositories
{
    public class ApparelColourRepository : IApparelColourRepository
    {
        private readonly AppDbContext _appDbContext;

        public ApparelColourRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<ApparelColour[]> GetAllApparelColoursAsync()
        {
            IQueryable<ApparelColour> query = _appDbContext.ApparelColours;
            return await query.ToArrayAsync();
        }

        public async Task<ApparelColour> GetApparelColourAsync(int apparelColourId)
        {
            return await _appDbContext.ApparelColours
                .FirstOrDefaultAsync(ac => ac.ApparelColourId == apparelColourId);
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

        public async Task<ApparelColour_Apparel[]> GetColorsByApparelIdAsync(int apparelId)
        {
            return await _appDbContext.ApparelColour_Apparels
                .Where(ac => ac.ApparelId == apparelId)
                .ToArrayAsync();
        }
    }
}
