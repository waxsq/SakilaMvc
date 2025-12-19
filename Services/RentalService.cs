using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models.Dto;

namespace SakilaMvc.Services
{
    public class RentalService
    {
        private readonly SakilaDbContext _context;
        public RentalService(SakilaDbContext context)
        {
            _context = context;
        }


        /// <summary>
        /// 查询过去30天的所有出租记录
        /// </summary>
        /// <returns></returns>
        public async Task<List<RentalDto>> QueryRentalLast30DayLambda()
        {
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;
            return await _context.Rentals
                .Where(r => r.LastUpdate >= startDate && r.LastUpdate <= endDate)
                .Select(r => new RentalDto
                {
                    RentalId = r.RentalId,
                    CustomerName = string.Concat(r.Customer.FirstName, r.Customer.LastName),
                    FilmName = r.Inventory.Film.Title,
                    RentalDate = r.ReturnDate
                })
                .ToListAsync();
                   
        }


        /// <summary>
        /// 查询过去30天的所有出租记录
        /// </summary>
        /// <returns></returns>
        public async Task<List<RentalDto>> QueryRentalLast30Day()
        {
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;
            return await (
                from rental in _context.Rentals
                join customer in _context.Customers on rental.CustomerId equals customer.CustomerId
                join inventory in _context.Inventories on rental.InventoryId equals inventory.InventoryId
                join film in _context.Films on inventory.FilmId equals film.FilmId
                where rental.LastUpdate >= startDate && rental.LastUpdate <= endDate
                select new RentalDto
                {
                    RentalId = rental.RentalId,
                    CustomerName = string.Concat(customer.FirstName, customer.LastName),
                    FilmName = film.Title,
                    RentalDate = rental.LastUpdate
                }
                          ).ToListAsync();

        }




    }
}
