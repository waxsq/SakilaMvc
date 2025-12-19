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

        [HttpGet("QueryAll")]
        public Task<List<FilmDto>> QueryAll()
        {
            return _filmService.QueryAll();
        }

        [HttpGet("QueryLimitFilms")]
        public Task<List<Film>> QueryLimitFilms()
        {
            return _filmService.QueryLimitFilms();
        }



        [HttpGet("QueryPriceTop5Films")]
        public Task<List<Film>> QueryPriceTop5Films()
        {
            return _filmService.QueryPriceTop5Films("");
        }


        [HttpGet("QueryMore50Films")]
        public Task<List<Film>> QueryMore50Films()
        {
            return _filmService.QueryMore50Films();
        }


        [HttpGet("QueryFilmAvaRental")]
        public Task<List<Film>> QueryFilmAvaRental()
        {
            return _filmService.QueryFilmAvaRental();
        }


        [HttpGet("QueryAllOrder")]
        public Task<List<Film>> QueryAllOrder()
        {
            return _filmService.QueryAllOrder();
        }
    }
}
