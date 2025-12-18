using Microsoft.AspNetCore.Mvc;
using SakilaMvc.Models;
using SakilaMvc.Service;

namespace SakilaMvc.Api
{
    [ApiController]
    [Route("film")]
    [Produces(contentType: "application/json")]
    public class FilmController : Controller
    {
        private readonly FilmService _filmService;
        public FilmController(FilmService filmService)
        {
            _filmService = filmService;
        }
        [HttpGet]
        public Task<List<Film>> QueryAll()
        {
            return _filmService.QueryAll();
        }
    }
}
