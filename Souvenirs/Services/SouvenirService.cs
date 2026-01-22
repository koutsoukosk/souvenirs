using Souvenirs.Models;

namespace Souvenirs.Services
{
    public class SouvenirService : ISouvenirService
    {
        static List<Souvenir> souvenirs = new List<Souvenir> {
            new Models.Souvenir {Id=1,SouvenirName="prison diary of Ho Chi Minh",CountryOfOrigin="Vietnam",Value=0,Quantity=1,FriendID="MPATIS" },
            new Models.Souvenir {Id=2,SouvenirName="t-shirt of Vietnam",CountryOfOrigin="Vietnam",Value=decimal.Parse("3"),Quantity=1,FriendID="MPATIS" },
            new Models.Souvenir {Id=3,SouvenirName="τσάντα με φανάρια",CountryOfOrigin="Vietnam",Value=decimal.Parse("1,3"),Quantity=1,FriendID="MKAK"}
        };
        public Task<Souvenir> AddSouvenirAsync(Souvenir souvenir)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteSouvenirAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Souvenir>> GetAllSouvenirsAsync() => await Task.FromResult(souvenirs);

        public async Task<Souvenir?> GetSouvenirByIdAsync(int id)
        {
            var result = souvenirs.FirstOrDefault(s => s.Id == id);
            return await Task.FromResult<Souvenir>(result);
        }

        public Task<bool> UpdateSouvenirAsync(int id, Souvenir souvenir)
        {
            throw new NotImplementedException();
        }
    }
}
