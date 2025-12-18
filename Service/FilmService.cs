using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models;

namespace SakilaMvc.Service
{
    public class FilmService
    {
        private SakilaDbContext _context;
        public FilmService(SakilaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Film>> QueryAll()
        {
            return await _context.Films.ToListAsync();
        } 
    }
}
