using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models.Dto;
using System.Linq;

namespace SakilaMvc.Services
{
    public class ActorService
    {
        private readonly SakilaDbContext _context;
        public ActorService(SakilaDbContext context)
        {
            _context = context;
        }

    }
}
