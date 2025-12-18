using Microsoft.AspNetCore.Mvc;
using SakilaMvc.Models;
using SakilaMvc.Models.Dto;
using SakilaMvc.Services;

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
        public Task<List<FilmDto>> QueryAll()
        {
            return _filmService.QueryAll();
        }
    }
}
