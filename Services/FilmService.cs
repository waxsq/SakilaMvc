using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models;
using SakilaMvc.Models.Dto;

namespace SakilaMvc.Services
{
    public class FilmService
    {
        private SakilaDbContext _context;
        public FilmService(SakilaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 查询所有电影的标题，描述，发行年份，租赁时长和租赁价格
        /// </summary>
        /// <returns></returns>
        public async Task<List<FilmDto>> QueryAll()
        {
            return await _context.Films
                .Select(f => new FilmDto
                {
                    Title = f.Title,
                    Description = f.Description,
                    ReleaseYear = f.ReleaseYear,
                    RentalDuration = f.RentalDuration,
                    RentalRate = f.RentalRate
                })
                .ToListAsync();
        }

        /// <summary>
        /// 查找评级为'PG-13'且时长超过2小时的电影
        /// </summary>
        /// <returns></returns>
        public async Task<List<Film>> QueryLimitFilms()
        {
            TimeSpan timeSpan = TimeSpan.FromHours(2);
            int lengthInMinutes = (int)timeSpan.TotalMinutes;
            return await _context.Films
                .Where(f => f.Rating.Equals("PG-13") && f.Length == lengthInMinutes)
                .Select(f => new Film
                {
                    Title = f.Title,
                    Rating = f.Rating,
                    Length = f.Length
                })
                .ToListAsync();
        }

        /// <summary>
        /// 找出租金最贵的5部电影
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<List<Film>> QueryPriceTop5Films(string keyword)
        {
            return await _context.Films
                .OrderByDescending(f => f.RentalRate)
                .Take(5)
                .Select(f => new Film
                {
                    Title = f.Title,
                    RentalRate = f.RentalRate
                })
                .ToListAsync();
        }


        /// <summary>
        /// -- 搜索所有标题包含'LOVE'的电影
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<List<Film>> QueryFilmsByKeyword(string keyword = "LOVE")
        {
            return await _context.Films
                .Where(f => f.Title.Contains(keyword))
                .Select(f => new Film
                {
                    Title = f.Title,
                    Description = f.Description,
                    ReleaseYear = f.ReleaseYear

                })
                .ToListAsync();
        }

        /// <summary>
        /// 查询所有不同的电影评级类型
        /// </summary>
        /// <returns></returns>
        public async Task<List<Film>> QueryDifferentFilms()
        {
            return await _context.Films
                .Select(f => new Film
                {
                    Rating = f.Rating
                })
                .Distinct()
                .ToListAsync();
        }

        /// <summary>
        /// 统计数据库中有多少部电影
        /// </summary>
        /// <returns></returns>
        public int CountFilms()
        {
            return _context.Films.Count();
        }


        public async Task<List<Film>> QueryMore50Films()
        {
            var popularRatings = await _context.Films
                .GroupBy(f => f.Rating)
                .Where(g => g.Count() > 50)
                .Select(g => g.Key)
                .ToListAsync();
            return await _context.Films
                .Where(f => popularRatings.Contains(f.Rating))
                .Select(f => new Film
                {
                    Rating = f.Rating
                })
                .ToListAsync();
        }
    }
}