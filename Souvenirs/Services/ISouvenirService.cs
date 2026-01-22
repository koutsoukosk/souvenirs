using Souvenirs.Models;

namespace Souvenirs.Services
{
    public interface ISouvenirService
    {
        Task<List<Souvenir>> GetAllSouvenirsAsync();
        Task<Souvenir?> GetSouvenirByIdAsync(int id);
        Task<Souvenir> AddSouvenirAsync(Souvenir souvenir);
        Task<bool> UpdateSouvenirAsync(int id, Souvenir souvenir);
        Task<bool> DeleteSouvenirAsync(int id);
    }
}
