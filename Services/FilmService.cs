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

        /// <summary>
        /// 找出电影数量超过50部的评级类型
        /// </summary>
        /// <returns></returns>
        public async Task<List<Film>> QueryMore50Films()
        {
            return await _context.Films
                .GroupBy(f => f.Rating)
                .Where(g => g.Count() > 50)
                .Select(g => new Film
                {
                    Rating = g.Key
                })
                .ToListAsync();
        }

        /// <summary>
        /// 计算每部电影的每日租金成本（rental_rate/rental_duration）
        /// </summary>
        /// <returns></returns>
        public async Task<List<Film>> QueryFilmAvaRental()
        {
            return await _context.Films
                .Select(f => new Film
                {
                    Title = f.Title,
                    RentalRate = Math.Round(f.RentalDuration.Equals(0) ? 0 : f.RentalRate / f.RentalDuration, 2)
                })
                .ToListAsync();
        }


        /// <summary>
        /// 查询电影，先按评级排序，同评级内按租金降序排列
        /// </summary>
        /// <returns></returns>
        public async Task<List<Film>> QueryAllOrder()
        {
            return await _context.Films
                .OrderByDescending(f => f.Rating)
                .ThenBy(f => f.RentalRate)
                .Select(f => new Film
                {
                    Title = f.Title,
                    Rating = f.Rating,
                    RentalRate = f.RentalRate
                })
                .ToListAsync();
        }


        public async Task<List<FilmDto>> QueryTitleCategory()
        {

            return  await _context.Films
               .SelectMany(f => f.FilmCategories,(film,filmCategory) => new FilmDto
               {
                   Title =film.Title,
                   CategoryName = filmCategory.Category.Name
               })
                .ToListAsync();
        }

        /// <summary>
        /// 查询同一年发行的电影
        /// </summary>
        /// <returns></returns>
        public async Task<List<FilmDto>> QuerySameYear()
        {
            return await (
                from film1 in _context.Films
                join film2 in _context.Films on film1.ReleaseYear equals film1.ReleaseYear
                select new FilmDto
                {
                    Title = film1.Title,
                    SameTitle = film2.Title,
                    ReleaseYear = film2.ReleaseYear
                }).ToListAsync();
        }

        /// <summary>
        /// 找出租金高于平均租金的电影
        /// </summary>
        /// <returns></returns>
        public async Task<List<FilmDto>> QueryMoreAva()
        {
            return await _context.Films
                .Where(c => _context.Films.Average(c => c.RentalRate) <= c.RentalRate)
                .Select(c => new FilmDto
                {
                    Title = c.Title,
                    RentalRate = c.RentalRate
                })
                .ToListAsync();
        }

        public async Task<List<FilmDto>> QueryMaxRateTop1()
        {
            return await (
                from f in _context.Films
                where f.FilmId == (
                    from f1 in _context.Films
                    join fc in _context.FilmCategories on f1.FilmId equals fc.FilmId
                    group fc.CategoryId into new {}
                )
                          )
        }
    }
}