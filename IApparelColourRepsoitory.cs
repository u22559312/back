using RunningSystemAPI.Models.Apparels;
using RunningSystemAPI.ViewModel;
using System.Threading.Tasks;

namespace RunningSystemAPI.Models.IRepositories
{
    public interface IApparelColourRepository
    {
        Task<bool> SaveChangesAsync();
        void Add<T>(T entity) where T : class;
        Task<ApparelColour[]> GetAllApparelColoursAsync();
        Task<ApparelColour> GetApparelColourAsync(int apparelColourId);
        Task<ApparelColour_Apparel[]> GetColorsByApparelIdAsync(int apparelId); 
        void Remove<T>(T entity) where T : class;
    }
}

