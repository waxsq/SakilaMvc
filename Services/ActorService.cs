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

        public async Task<List<ActorDto>> QueryAcotrRelation(int actorId = 1)
        {
            //指定演员名称，以及出演的电影
            var inputActorQuerable = await _context.Actors
                .Where(a => a.ActorId == actorId)
                .Select(a => new
                {
                    ActorId = a.ActorId,
                    ActorName = string.Concat(a.FirstName, a.LastName),
                    FilmIds = a.FilmActors.Select(x => x.FilmId).ToList()
                })
                .FirstOrDefaultAsync();

            if (inputActorQuerable == null) return new List<ActorDto>();

            var collaboratorIds = await _context.FilmActors
                .Where(fa => inputActorQuerable.FilmIds.Contains(fa.FilmId) && fa.ActorId != actorId)
                .Select(fa => fa.ActorId)
                .Distinct()
                .ToListAsync();

            if (!collaboratorIds.Any())
            {
                return new List<ActorDto>
                {
                    new ActorDto
                    {
                        ActorName = inputActorQuerable.ActorName
                    }
                };
            }


            await _context.Actors
                .Where(a => )

        }
    }
}
