using Souvenirs.Models;

namespace Souvenirs.Services
{

    public class FriendService() : IFriendService
    {
        static List<Friend> souvenirs = new List<Friend> {
            new Models.Friend {Id=1,FriendName="Μπάτης Καπόπουλος",FriendCode="Mpatis" },
            new Models.Friend {Id=2,FriendName="Μαρία Κακοδήμου",FriendCode="MKak"  }
        };
     
        public Task<Friend> AddFriendAsync(Friend friend)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteFriendAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Friend>> GetAllFriendsAsync() => await Task.FromResult(souvenirs);
      

        public Task<Friend> GetFriendByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateFriendAsync(int id, Friend friend)
        {
            throw new NotImplementedException();
        }
    }
}
