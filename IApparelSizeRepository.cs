using RunningSystemAPI.Models.Apparels;
using System.Threading.Tasks;

namespace RunningSystemAPI.Models.IRepositories
{
    public interface IApparelSizeRepository
    {
        Task<bool> SaveChangesAsync();
        void Add<T>(T entity) where T : class;
        Task<ApparelSize[]> GetAllApparelSizesAsync();
        Task<ApparelSize> GetApparelSizeAsync(int sizeId); 
        Task<ApparelSize_Apparel[]> GetSizesByApparelIdAsync(int sizeId);
        void Remove<T>(T entity) where T : class;
    }
}
