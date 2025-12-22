using Microsoft.AspNetCore.Mvc;
using SakilaMvc.Models.Dto;
using SakilaMvc.Services;

namespace SakilaMvc.Api
{
    [ApiController]
    [Route("Actor")]
    public class ActorController : Controller
    {
        private readonly ActorService _actorService;
        public ActorController(ActorService actorService)
        {
            _actorService = actorService;
        }
        public Task<List<ActorDto>> QueryAcotrRelation()
        {
            return _actorService.QueryAcotrRelation();
        }
    }
}
