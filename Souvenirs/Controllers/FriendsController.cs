using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Souvenirs.Models;
using Souvenirs.Services;

namespace Souvenirs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FriendsController(IFriendService service) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<Friend>>> GetFriends() => await Task.FromResult(Ok(await service.GetAllFriendsAsync()));
    }
}
