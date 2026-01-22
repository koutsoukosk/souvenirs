using Souvenirs.Models;

namespace Souvenirs.Services
{
    public interface IFriendService
    {
        Task<List<Friend>> GetAllFriendsAsync();
        Task<Friend> GetFriendByIdAsync(int id);
        Task<Friend> AddFriendAsync(Friend friend);
        Task<bool> UpdateFriendAsync(int id, Friend friend);
        Task<bool> DeleteFriendAsync(int id);
    }
}
