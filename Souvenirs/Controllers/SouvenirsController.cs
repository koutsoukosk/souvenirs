using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Souvenirs.Models;
using Souvenirs.Services;

namespace Souvenirs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SouvenirsController(ISouvenirService service ) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Souvenir>>> GetSouvenirs()=>await Task.FromResult(Ok(await service.GetAllSouvenirsAsync()));
        [HttpGet("{id}")]
        public async Task<ActionResult<Souvenir>> GetSouvenir(int id) {
            var souvenir=await service.GetSouvenirByIdAsync(id);
            return souvenir is null? NotFound("Souvenir with this id has not been found.") : Ok(souvenir);
        }
    }
}
