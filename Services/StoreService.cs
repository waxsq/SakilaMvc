using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models;
using SakilaMvc.Models.Dto;

namespace SakilaMvc.Services
{
    public class StoreService
    {
        private readonly SakilaDbContext _context;
        public StoreService(SakilaDbContext context)
        {
            _context = context;
        }


        public async Task<List<StaffDto>> QueryStaffInfoLambda()
        {
            return await _context.Stores
                .SelectMany(s => s.staff,(store,staff) => new StaffDto
                {
                    StaffName = staff.Username,
                    StoreId = store.StoreId,
                    Email = staff.Email
                })
                .ToListAsync();
        }

        public async Task<List<StaffDto>> QueryStaffInfo()
        {
            return await (
                from store in _context.Stores
                join staff in _context.staff on store.StoreId equals staff.StoreId
                select new StaffDto
                {
                    StaffName = staff.Username,
                    StoreId = store.StoreId,
                    Email = staff.Email
                }
                ).ToListAsync();
        }
    }
}
